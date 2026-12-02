'use client'

import { useState, type FormEvent } from 'react'
import { useLocale } from './Providers'
import { Score } from './Score'
import {
  useGetBaseValuesQuery, useGetObjectAssessmentQuery, useGetQuestionnaireQuery,
  useSubmitQuestionnaireMutation, type QuestionDefinition,
} from '@/lib/generatedApi'
import { localized, strings } from '@/lib/i18n'

type FormValue = string | string[]

export function AssessmentView({ objectId, canSubmit }: { objectId: string, canSubmit: boolean }) {
  const { locale } = useLocale()
  const t = strings[locale]
  const questionnaire = useGetQuestionnaireQuery({ code: 'infrastructure' })
  const definitions = useGetBaseValuesQuery()
  const assessment = useGetObjectAssessmentQuery({ id: objectId }, { refetchOnMountOrArgChange: true })
  const [submit, { isLoading: isSubmitting }] = useSubmitQuestionnaireMutation()
  const [editing, setEditing] = useState(false)
  const [form, setForm] = useState<Record<string, FormValue>>({})
  const [error, setError] = useState('')
  if (questionnaire.isLoading || definitions.isLoading || assessment.isLoading) return <p>{t.loading}</p>
  if (questionnaire.isError || definitions.isError || assessment.isError || !questionnaire.data || !definitions.data || !assessment.data)
    return <p className="error">{t.error}</p>

  const questions = questionnaire.data.questions
  const current = assessment.data
  const showForm = canSubmit && (current.score === null || editing)
  const update = (code: string, value: FormValue) => setForm(previous => ({ ...previous, [code]: value }))
  const onSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setError('')
    const answers = [] as { questionCode: string, value: unknown }[]
    for (const question of questions) {
      const input = form[question.code]
      const empty = input === undefined || input === '' || (Array.isArray(input) && input.length === 0)
      if (empty) {
        if (question.isRequired) { setError(t.invalidForm); return }
        continue
      }
      answers.push({ questionCode: question.code, value: question.type === 'Number' ? Number(input) : input })
    }
    try {
      await submit({ id: objectId, submissionRequest: { questionnaireCode: questionnaire.data.code, answers } }).unwrap()
      await assessment.refetch()
      setEditing(false)
      setForm({})
    } catch { setError(t.error) }
  }
  const answerLabel = (question: QuestionDefinition, value: unknown) => {
    if (Array.isArray(value)) return value.map(code => localized(question.options.find(x => x.code === code)?.text, locale)).join(', ')
    if (question.type === 'SingleChoice') return localized(question.options.find(x => x.code === value)?.text, locale)
    return String(value ?? '')
  }
  return <div className="sectionStack">
    <section className="card">
      <div className="row"><h2>{t.score}</h2>{canSubmit && current.score !== null && !editing && <button onClick={() => setEditing(true)}>{t.retake}</button>}</div>
      <Score value={current.score} locale={locale} large />
      {current.submittedAt && <p className="muted">{t.submittedAt}: {new Date(current.submittedAt).toLocaleString(locale === 'ru' ? 'ru-RU' : 'en-US')}</p>}
    </section>
    {current.baseValues.length > 0 && <section className="card"><h2>{t.baseValues}</h2><table><thead><tr><th>{t.baseValues}</th><th>{t.value}</th></tr></thead><tbody>
      {current.baseValues.map(item => {
        const definition = definitions.data.find(x => x.code === item.baseValueCode)
        const value = Number(item.value)
        const display = definition?.unit === 'Percent' ? `${value}%` : definition?.unit === 'Boolean' ? (value ? t.yes : t.no) : value
        return <tr key={item.baseValueCode}><td>{localized(definition?.name, locale) || item.baseValueCode}</td><td>{display}</td></tr>
      })}
    </tbody></table></section>}
    {!showForm && current.answers.length > 0 && <section className="card"><h2>{t.answers}</h2><dl className="answerList">{current.answers.map(item => {
      const question = questions.find(x => x.code === item.questionCode)
      return <div key={item.questionCode}><dt>{localized(question?.text, locale) || item.questionCode}</dt><dd>{question ? answerLabel(question, item.value) : String(item.value)}</dd></div>
    })}</dl></section>}
    {showForm && <section className="card"><h2>{localized(questionnaire.data.title, locale)}</h2><form className="questionnaire" onSubmit={onSubmit}>
      {questions.map(question => <fieldset key={question.code}>
        <legend>{localized(question.text, locale)} {question.isRequired && <span className="required">* {t.required}</span>}</legend>
        {question.type === 'Number' && <input type="number" min="0" step="any" value={String(form[question.code] ?? '')} onChange={e => update(question.code, e.target.value)} />}
        {question.type === 'Text' && <textarea value={String(form[question.code] ?? '')} onChange={e => update(question.code, e.target.value)} />}
        {question.type === 'SingleChoice' && <select value={String(form[question.code] ?? '')} onChange={e => update(question.code, e.target.value)}>
          <option value="">{t.select}</option>{question.options.map(option => <option key={option.code} value={option.code}>{localized(option.text, locale)}</option>)}
        </select>}
        {question.type === 'MultipleChoice' && <div className="choices">{question.options.map(option => {
          const selected = Array.isArray(form[question.code]) ? form[question.code] as string[] : []
          return <label key={option.code}><input type="checkbox" checked={selected.includes(option.code)} onChange={e => update(question.code, e.target.checked ? [...selected, option.code] : selected.filter(x => x !== option.code))} />{localized(option.text, locale)}</label>
        })}</div>}
      </fieldset>)}
      {error && <p className="error">{error}</p>}
      <div className="row"><button className="primary" type="submit" disabled={isSubmitting}>{t.submit}</button>{editing && <button type="button" onClick={() => setEditing(false)}>{t.cancel}</button>}</div>
    </form></section>}
    {!canSubmit && current.score === null && <p className="muted">{t.noAssessment}</p>}
  </div>
}

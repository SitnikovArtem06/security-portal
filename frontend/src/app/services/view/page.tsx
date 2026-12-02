'use client'

import { Suspense, useRef, useState } from 'react'
import Link from 'next/link'
import { useSearchParams } from 'next/navigation'
import { AppShell } from '@/components/AppShell'
import { AuthGate } from '@/components/AuthGate'
import { useLocale } from '@/components/Providers'
import { apiError, statusLabel } from '@/components/ObjectServices'
import {
  useGetMeQuery, useGetServiceQuery, useGetServiceTypesQuery, useGetRoadMapStepCatalogQuery,
  useAddServiceCommentMutation, useSetServiceBudgetMutation, useAddServiceStepMutation,
  useUpdateServiceStepMutation, useReorderServiceStepsMutation, useDeleteServiceStepMutation,
  useUploadServiceAttachmentMutation, portalApi,
  useDeleteServiceAttachmentMutation, useSendServiceToCustomerMutation, useApproveServiceMutation,
  useReturnServiceMutation, useRejectServiceMutation,
  type ServiceStepResponse, type ServiceCommentResponse,
} from '@/lib/generatedApi'
import { localized, strings } from '@/lib/i18n'
import { store } from '@/lib/store'

function Content() {
  const id = useSearchParams().get('id') ?? ''
  const { locale } = useLocale()
  const t = strings[locale]
  const me = useGetMeQuery()
  const query = useGetServiceQuery({ id }, { skip: !id, refetchOnMountOrArgChange: true })
  const types = useGetServiceTypesQuery()
  const catalog = useGetRoadMapStepCatalogQuery()
  const [addComment] = useAddServiceCommentMutation()
  const [setBudget] = useSetServiceBudgetMutation()
  const [addStep] = useAddServiceStepMutation()
  const [updateStep] = useUpdateServiceStepMutation()
  const [reorder] = useReorderServiceStepsMutation()
  const [deleteStep] = useDeleteServiceStepMutation()
  const [upload] = useUploadServiceAttachmentMutation()
  const [deleteAttachment] = useDeleteServiceAttachmentMutation()
  const [send] = useSendServiceToCustomerMutation()
  const [approve] = useApproveServiceMutation()
  const [returnService] = useReturnServiceMutation()
  const [reject] = useRejectServiceMutation()
  const [error, setError] = useState('')
  const [commentText, setCommentText] = useState('')
  const [transitionComment, setTransitionComment] = useState('')
  const [stepCode, setStepCode] = useState('')
  const [budgetText, setBudgetText] = useState('')
  const dragging = useRef<string | null>(null)
  const service = query.data
  const role = me.data?.role
  const definition = types.data?.find(x => x.type === service?.type)
  const operatorEditing = role === 'Operator' && ['Draft', 'ReturnedForRevision'].includes(service?.status ?? '')
  const customerEditing = role === 'Customer' && service?.status !== 'Approved' && service?.status !== 'Rejected'
  const canComment = service && !['Approved', 'Rejected'].includes(service.status)
  const run = async (operation: () => Promise<unknown>) => {
    setError('')
    try {
      await operation(); await query.refetch()
      await store.dispatch(portalApi.endpoints.getPendingServiceCounts.initiate(undefined, { subscribe: false, forceRefetch: true })).unwrap()
      if (service) await store.dispatch(portalApi.endpoints.listObjectServices.initiate({ objectId: service.protectedObjectId }, { subscribe: false, forceRefetch: true })).unwrap()
    }
    catch (value) { setError(apiError(value, t.error)) }
  }
  const money = (value: number | string) => `${new Intl.NumberFormat(locale === 'ru' ? 'ru-RU' : 'en-US').format(Number(value))} ${t.currency}`
  const submitComment = (stepId: string | null, text: string, clear: () => void) =>
    run(async () => { await addComment({ id, addCommentRequest: { stepId, text } }).unwrap(); clear() })
  const act = (name: 'send' | 'approve' | 'return' | 'reject') => run(async () => {
    const request = { id, transitionRequest: { comment: transitionComment || null } }
    if (name === 'send') await send(request).unwrap()
    if (name === 'approve') await approve(request).unwrap()
    if (name === 'return') await returnService(request).unwrap()
    if (name === 'reject') await reject(request).unwrap()
    setTransitionComment('')
  })
  const move = (targetId: string) => {
    if (!service || !dragging.current || dragging.current === targetId) return
    const ids = service.steps.map(x => x.id)
    const from = ids.indexOf(dragging.current)
    const to = ids.indexOf(targetId)
    ids.splice(to, 0, ids.splice(from, 1)[0])
    dragging.current = null
    run(async () => { await reorder({ id, reorderStepsRequest: { stepIds: ids } }).unwrap() })
  }
  const uploadFile = (file: File) => {
    if (file.size > 20 * 1024 * 1024) { setError(t.fileTooLarge); return }
    run(async () => {
      const base64Content = await new Promise<string>((resolve, rejectRead) => {
        const reader = new FileReader()
        reader.onload = () => resolve(String(reader.result).split(',')[1])
        reader.onerror = () => rejectRead(reader.error)
        reader.readAsDataURL(file)
      })
      await upload({ id, uploadAttachmentRequest: { fileName: file.name, base64Content } }).unwrap()
    })
  }
  const downloadFile = (attachmentId: string) => run(async () => {
    const data = await store.dispatch(portalApi.endpoints.downloadServiceAttachment.initiate({ id, attachmentId }, { subscribe: false, forceRefetch: true })).unwrap()
    const bytes = Uint8Array.from(atob(data.base64Content), char => char.charCodeAt(0))
    const url = URL.createObjectURL(new Blob([bytes], { type: data.contentType }))
    const link = document.createElement('a')
    link.href = url; link.download = data.fileName; link.click()
    setTimeout(() => URL.revokeObjectURL(url), 1000)
  })
  return <AppShell>
    {service && <Link className="backLink" href={role === 'Operator' ? `/operator/objects/view/?id=${service.protectedObjectId}` : `/objects/view/?id=${service.protectedObjectId}`}>← {t.back}</Link>}
    {!id || query.isError || types.isError || catalog.isError ? <p className="error">{t.error}</p>
      : query.isLoading || types.isLoading || catalog.isLoading || !service || !types.data || !catalog.data ? <p>{t.loading}</p> : <>
        <div className="pageHeader"><h1>{localized(definition?.title, locale) || service.type}</h1>
          <p>{t.serviceStatus}: <strong>{statusLabel(service.status, locale, role)}</strong></p>
          <p className="muted">{localized(definition?.description, locale)}</p></div>
        {error && <p className="error">{error}</p>}
        {definition?.hasBudget && <section className="card"><h2>{t.budget}</h2>
          <p>{t.totalCost}: <strong>{money(service.totalCost)}</strong></p>
          {service.budgetLimit !== null && Number(service.totalCost) > Number(service.budgetLimit) &&
            <p className="error">{t.overBudget}: {money(Number(service.totalCost) - Number(service.budgetLimit))}</p>}
          {customerEditing ? <div className="row"><input type="number" min="0" step="0.01" placeholder={service.budgetLimit === null ? t.budget : String(service.budgetLimit)} value={budgetText} onChange={e => setBudgetText(e.target.value)} />
            <button onClick={() => run(async () => { await setBudget({ id, setBudgetRequest: { budgetLimit: budgetText ? Number(budgetText) : null } }).unwrap(); setBudgetText('') })}>{t.save}</button></div>
            : <p>{t.budget}: {service.budgetLimit === null ? '—' : money(service.budgetLimit)}</p>}
        </section>}
        {definition?.hasSteps && <section className="card"><h2>{t.steps}</h2>
          {operatorEditing && <><p className="muted">{t.dragHint}</p><div className="row"><select value={stepCode} onChange={e => setStepCode(e.target.value)}><option value="">{t.select}</option>
            {catalog.data.map(item => <option key={item.code} value={item.code}>{localized(item.title, locale)}</option>)}</select>
            <button disabled={!stepCode} onClick={() => run(async () => { await addStep({ id, addStepRequest: { stepCode } }).unwrap(); setStepCode('') })}>{t.addStep}</button></div></>}
          {service.steps.length === 0 && <p className="muted">{t.noItems}</p>}
          <div className="stepList">{service.steps.map(step => <div className="stepCard" key={step.id}
            draggable={operatorEditing} onDragStart={() => { dragging.current = step.id }} onDragOver={e => { if (operatorEditing) e.preventDefault() }} onDrop={e => { e.preventDefault(); move(step.id) }}>
            <h3>{step.order}. {localized(step.title, locale)} <span className="muted">({service.comments.filter(x => x.stepId === step.id).length} {t.comments.toLowerCase()})</span></h3>
            <p>{localized(step.description, locale)}</p>
            <p>{t.measureType}: {t[step.measureType as 'Technical' | 'Organizational' | 'Legal'] ?? step.measureType}</p>
            <p>{t.cost}: {money(step.estimatedCost)}{step.dependsOnStepId && ` · ${t.dependency}: ${localized(service.steps.find(x => x.id === step.dependsOnStepId)?.title, locale)}`}</p>
            {operatorEditing && <StepEditor step={step} steps={service.steps} onSave={(cost, dependsOnStepId) => run(async () => { await updateStep({ id, stepId: step.id, updateStepRequest: { estimatedCost: cost, dependsOnStepId } }).unwrap() })}
              onDelete={() => { if (confirm(t.confirmDeleteStep)) run(async () => { await deleteStep({ id, stepId: step.id }).unwrap() }) }} />}
            <div className="stepDiscussion">{service.comments.filter(x => x.stepId === step.id).map(item => <CommentItem key={item.id} item={item} currentId={me.data?.id ?? ''} role={role ?? ''} stepTitles={catalog.data} />)}
              {canComment && <CommentForm onSubmit={(text, clear) => submitComment(step.id, text, clear)} />}</div>
          </div>)}</div>
        </section>}
        {definition?.hasReport && <section className="card"><h2>{t.report}</h2>
          {service.attachments.length === 0 && <p className="muted">{t.noItems}</p>}
          {service.attachments.map(file => <div className="row attachmentRow" key={file.id}><span>{file.fileName} ({Math.ceil(Number(file.sizeBytes) / 1024)} KB)</span>
            <button onClick={() => downloadFile(file.id)}>{t.download}</button>
            {operatorEditing && <button onClick={() => { if (confirm(t.confirmDeleteFile)) run(async () => { await deleteAttachment({ id, attachmentId: file.id }).unwrap() }) }}>{t.remove}</button>}</div>)}
          {operatorEditing && <label className="uploadLabel">{t.uploadReport} <input type="file" accept=".pdf,.docx,.xlsx,.zip" onChange={e => { const file = e.target.files?.[0]; if (file) uploadFile(file); e.target.value = '' }} /></label>}
        </section>}
        <section className="card"><h2>{t.comments}</h2>
          {service.comments.filter(x => x.stepId === null).map(item => <CommentItem key={item.id} item={item} currentId={me.data?.id ?? ''} role={role ?? ''} stepTitles={catalog.data} />)}
          {canComment && <CommentForm onSubmit={(text, clear) => submitComment(null, text, clear)} />}
        </section>
        {(operatorEditing || service.status === 'AwaitingCustomerApproval' && role === 'Customer') && <section className="card"><h2>{t.serviceStatus}</h2>
          <textarea placeholder={t.transitionComment} value={transitionComment} onChange={e => setTransitionComment(e.target.value)} />
          <div className="row">{operatorEditing && <button className="primary" onClick={() => act('send')}>{t.sendToCustomer}</button>}
            {role === 'Customer' && service.status === 'AwaitingCustomerApproval' && <><button className="primary" onClick={() => act('approve')}>{t.approve}</button><button onClick={() => act('return')}>{t.returnForRevision}</button></>}
            <button onClick={() => act('reject')}>{t.reject}</button></div>
        </section>}
      </>}
  </AppShell>
}

function StepEditor({ step, steps, onSave, onDelete }: { step: ServiceStepResponse, steps: ServiceStepResponse[],
  onSave: (cost: number, dependency: string | null) => void, onDelete: () => void }) {
  const { locale } = useLocale()
  const t = strings[locale]
  const [cost, setCost] = useState(String(step.estimatedCost))
  const [dependency, setDependency] = useState(step.dependsOnStepId ?? '')
  return <div className="row stepControls"><input aria-label={t.cost} type="number" min="0" step="0.01" value={cost} onChange={e => setCost(e.target.value)} />
    <select aria-label={t.dependency} value={dependency} onChange={e => setDependency(e.target.value)}><option value="">{t.noDependency}</option>
      {steps.filter(x => x.id !== step.id).map(item => <option key={item.id} value={item.id}>{localized(item.title, locale)}</option>)}</select>
    <button onClick={() => onSave(Number(cost), dependency || null)}>{t.save}</button><button onClick={onDelete}>{t.remove}</button></div>
}

function CommentItem({ item, currentId, role, stepTitles }: { item: ServiceCommentResponse, currentId: string, role: string,
  stepTitles: { title: Record<string, string> }[] }) {
  const { locale } = useLocale()
  const t = strings[locale]
  const author = item.authorUserId === currentId ? t.you : role === 'Customer' ? t.operator : t.customer
  const stepTitle = localized(stepTitles.find(x => x.title.ru === item.stepTitleSnapshot)?.title, locale) || item.stepTitleSnapshot
  return <div className="comment"><strong>{author}</strong> <span className="muted">{new Date(item.createdAt).toLocaleString(locale === 'ru' ? 'ru-RU' : 'en-US')}</span>
    {item.stepTitleSnapshot && !item.stepId && <p className="muted">{t.toDeletedStep} «{stepTitle}»</p>}
    <p>{item.text}</p></div>
}

function CommentForm({ onSubmit }: { onSubmit: (text: string, clear: () => void) => void }) {
  const { locale } = useLocale()
  const t = strings[locale]
  const [text, setText] = useState('')
  return <div className="commentForm"><textarea aria-label={t.comment} value={text} onChange={e => setText(e.target.value)} />
    <button disabled={!text.trim()} onClick={() => onSubmit(text, () => setText(''))}>{t.addComment}</button></div>
}

export default function ServicePage() {
  return <AuthGate roles={['Customer', 'Operator']}><Suspense fallback={null}><Content /></Suspense></AuthGate>
}

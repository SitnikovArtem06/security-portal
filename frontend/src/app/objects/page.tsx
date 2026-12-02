'use client'

import { useState } from 'react'
import Link from 'next/link'
import { useRouter } from 'next/navigation'
import { AuthGate } from '@/components/AuthGate'
import { AppShell } from '@/components/AppShell'
import { Score } from '@/components/Score'
import { useLocale } from '@/components/Providers'
import { useCreateObjectMutation, useListObjectsQuery } from '@/lib/generatedApi'
import { kindLabel, strings } from '@/lib/i18n'

function Content() {
  const { locale } = useLocale()
  const t = strings[locale]
  const router = useRouter()
  const { data, isLoading, isError, refetch } = useListObjectsQuery(undefined, { refetchOnMountOrArgChange: true })
  const [create, { isLoading: isSaving }] = useCreateObjectMutation()
  const [showForm, setShowForm] = useState(false)
  const [name, setName] = useState('')
  const [kind, setKind] = useState('InformationSystem')
  const [description, setDescription] = useState('')
  const [error, setError] = useState('')
  const onCreate = async (event: React.FormEvent) => {
    event.preventDefault()
    setError('')
    if (!name.trim()) { setError(t.invalidForm); return }
    try {
      const object = await create({ createObjectRequest: { name, kind, description: description || null } }).unwrap()
      await refetch()
      router.push(`/objects/view/?id=${object.id}`)
    } catch { setError(t.error) }
  }
  const kinds = ['WholeOrganization', 'Branch', 'InformationSystem', 'AutomatedSystem', 'Other']
  return <AppShell><div className="pageHeader row"><div><h1>{t.objects}</h1></div><button className="primary" onClick={() => setShowForm(!showForm)}>{t.createObject}</button></div>
    {showForm && <form className="card formCard" onSubmit={onCreate}>
      <label>{t.objectName}<input value={name} onChange={e => setName(e.target.value)} maxLength={300} required /></label>
      <label>{t.kind}<select value={kind} onChange={e => setKind(e.target.value)}>{kinds.map(value => <option key={value} value={value}>{kindLabel(value, locale)}</option>)}</select></label>
      <label>{t.description}<textarea value={description} onChange={e => setDescription(e.target.value)} maxLength={2000} /></label>
      {error && <p className="error">{error}</p>}
      <div className="row"><button className="primary" type="submit" disabled={isSaving}>{t.save}</button><button type="button" onClick={() => setShowForm(false)}>{t.cancel}</button></div>
    </form>}
    {isLoading ? <p>{t.loading}</p> : isError ? <p className="error">{t.error}</p> : !data?.length ? <p>{t.noItems}</p> : <div className="cards">{data.map(item => <Link className="card cardLink" href={`/objects/view/?id=${item.id}`} key={item.id}><h2>{item.name}</h2><p>{t.kind}: {kindLabel(item.kind, locale)}</p><Score value={item.score} locale={locale} /></Link>)}</div>}
  </AppShell>
}

export default function ObjectsPage() { return <AuthGate roles={['Customer']}><Content /></AuthGate> }

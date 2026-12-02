'use client'

import { Suspense } from 'react'
import Link from 'next/link'
import { useSearchParams } from 'next/navigation'
import { AppShell } from '@/components/AppShell'
import { AuthGate } from '@/components/AuthGate'
import { AssessmentView } from '@/components/AssessmentView'
import { ObjectServices } from '@/components/ObjectServices'
import { useLocale } from '@/components/Providers'
import { useGetObjectQuery } from '@/lib/generatedApi'
import { kindLabel, strings } from '@/lib/i18n'

function Content() {
  const id = useSearchParams().get('id') ?? ''
  const { locale } = useLocale()
  const t = strings[locale]
  const { data, isLoading, isError } = useGetObjectQuery({ id }, { skip: !id, refetchOnMountOrArgChange: true })
  return <AppShell><Link className="backLink" href="/operator/companies/">← {t.back}</Link>
    {!id || isError ? <p className="error">{t.error}</p> : isLoading || !data ? <p>{t.loading}</p> : <>
      <div className="pageHeader"><h1>{data.name}</h1><p className="muted">{t.kind}: {kindLabel(data.kind, locale)}</p>{data.description && <p>{data.description}</p>}</div>
      <AssessmentView objectId={id} canSubmit={false} />
      <ObjectServices objectId={id} assessed={data.score !== null} canOrder={false} />
    </>}
  </AppShell>
}

export default function OperatorObjectPage() {
  return <AuthGate roles={['Operator']}><Suspense fallback={null}><Content /></Suspense></AuthGate>
}

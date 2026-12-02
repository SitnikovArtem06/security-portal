'use client'

import { Suspense } from 'react'
import Link from 'next/link'
import { useSearchParams } from 'next/navigation'
import { AppShell } from '@/components/AppShell'
import { AuthGate } from '@/components/AuthGate'
import { useLocale } from '@/components/Providers'
import { Score } from '@/components/Score'
import { useGetOrganizationQuery, useListOrganizationObjectsQuery } from '@/lib/generatedApi'
import { kindLabel, strings } from '@/lib/i18n'

function Content() {
  const id = useSearchParams().get('id') ?? ''
  const { locale } = useLocale()
  const t = strings[locale]
  const organization = useGetOrganizationQuery({ id }, { skip: !id })
  const objects = useListOrganizationObjectsQuery({ id }, { skip: !id, refetchOnMountOrArgChange: true })
  return <AppShell><Link className="backLink" href="/operator/companies/">← {t.back}</Link>
    {!id || organization.isError || objects.isError ? <p className="error">{t.noOrganization}</p> : organization.isLoading || objects.isLoading || !organization.data ? <p>{t.loading}</p> : <>
      <div className="pageHeader"><h1>{organization.data.name}</h1><p className="muted">{organization.data.inn && `${t.inn}: ${organization.data.inn}`}{organization.data.region && ` · ${t.region}: ${organization.data.region}`}</p></div>
      <h2>{t.objects}</h2>
      {!objects.data?.length ? <p>{t.noItems}</p> : <div className="cards">{objects.data.map(item => <Link className="card cardLink" key={item.id} href={`/operator/objects/view/?id=${item.id}`}><h2>{item.name}</h2><p>{t.kind}: {kindLabel(item.kind, locale)}</p><Score value={item.score} locale={locale} /></Link>)}</div>}
    </>}
  </AppShell>
}

export default function CompanyPage() {
  return <AuthGate roles={['Operator']}><Suspense fallback={null}><Content /></Suspense></AuthGate>
}

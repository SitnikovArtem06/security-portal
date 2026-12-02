'use client'

import Link from 'next/link'
import { AuthGate } from '@/components/AuthGate'
import { AppShell } from '@/components/AppShell'
import { useLocale } from '@/components/Providers'
import { useListOrganizationsQuery, useListObjectsQuery, useGetPendingServiceCountsQuery } from '@/lib/generatedApi'
import { strings } from '@/lib/i18n'

function Content() {
  const { locale } = useLocale()
  const t = strings[locale]
  const { data, isLoading, isError } = useListOrganizationsQuery()
  const objects = useListObjectsQuery(undefined, { refetchOnMountOrArgChange: true })
  const pending = useGetPendingServiceCountsQuery(undefined, { refetchOnMountOrArgChange: true })
  return <AppShell><div className="pageHeader"><h1>{t.companies}</h1></div>
    {isLoading || objects.isLoading || pending.isLoading ? <p>{t.loading}</p> : isError || objects.isError || pending.isError ? <p className="error">{t.error}</p> : !data?.length ? <p>{t.noItems}</p> : <div className="cards">{data.map(item => {
      const companyObjects = objects.data?.filter(x => x.organizationId === item.id) ?? []
      const count = companyObjects.reduce((sum, object) => sum + Number(pending.data?.find(x => x.objectId === object.id)?.count ?? 0), 0)
      return <Link className="card cardLink" href={`/operator/companies/view/?id=${item.id}`} key={item.id}><h2>{item.name}</h2>{item.inn && <p>{t.inn}: {item.inn}</p>}{item.region && <p>{t.region}: {item.region}</p>}
        <p>{t.objects}: {companyObjects.length}</p><p>{t.pending}: {count}</p></Link>
    })}</div>}
  </AppShell>
}

export default function CompaniesPage() { return <AuthGate roles={['Operator']}><Content /></AuthGate> }

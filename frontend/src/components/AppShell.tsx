'use client'

import Link from 'next/link'
import { useGetMeQuery, useChangeLocaleMutation, useListObjectsQuery, useListOrganizationsQuery, useGetPendingServiceCountsQuery, useListObjectServicesQuery, useGetServiceTypesQuery } from '@/lib/generatedApi'
import { baseApi } from '@/lib/baseApi'
import { store } from '@/lib/store'
import { roleLabel, strings, localized, type Locale } from '@/lib/i18n'
import { useLocale } from './Providers'

export function AppShell({ children }: { children: React.ReactNode }) {
  const { locale, setLocale } = useLocale()
  const t = strings[locale]
  const { data: user } = useGetMeQuery()
  const objects = useListObjectsQuery(undefined, { skip: user?.role !== 'Customer' && user?.role !== 'Operator', refetchOnMountOrArgChange: true })
  const organizations = useListOrganizationsQuery(undefined, { skip: user?.role !== 'Operator' })
  const pending = useGetPendingServiceCountsQuery(undefined, { skip: !user || user.role === 'Administrator', pollingInterval: 15000 })
  const serviceTypes = useGetServiceTypesQuery(undefined, { skip: user?.role !== 'Customer' })
  const countFor = (id: string) => Number(pending.data?.find(x => x.objectId === id)?.count ?? 0)
  const [changeLocale] = useChangeLocaleMutation()
  const onLocale = async (value: Locale) => {
    setLocale(value)
    try { await changeLocale({ localeRequest: { locale: value } }).unwrap() } catch { /* keep local language until retry */ }
  }
  const logout = () => {
    sessionStorage.removeItem('token')
    store.dispatch(baseApi.util.resetApiState())
    window.location.assign('/login/')
  }
  const initials = user?.fullName?.split(' ').map(x => x[0]).join('').slice(0, 2).toUpperCase() ?? '?'
  return <>
    <header className="topbar">
      <Link href="/" className="brand">{t.portal}</Link>
      <div className="topActions">
        <label>{t.language} <select aria-label={t.language} value={locale} onChange={e => onLocale(e.target.value as Locale)}><option value="ru">RU</option><option value="en">EN</option></select></label>
        <details className="profile"><summary><span className="avatar">{initials}</span></summary><div className="profileMenu"><strong>{user?.fullName}</strong><span>{roleLabel(user?.role ?? '', locale)}</span><button onClick={logout}>{t.logout}</button></div></details>
      </div>
    </header>
    <div className="layout">
      <aside className="sidebar"><nav>
        {user?.role === 'Customer' && <><Link href="/objects/">{t.objects}</Link>{objects.data?.map(item => <div key={item.id}>
          <Link className="nestedLink" href={`/objects/view/?id=${item.id}`}>{item.name}<Badge count={countFor(item.id)} /></Link>
          <ObjectServiceNav objectId={item.id} locale={locale} types={serviceTypes.data ?? []} />
        </div>)}</>}
        {user?.role === 'Operator' && <><Link href="/operator/companies/">{t.companies}</Link>{organizations.data?.map(company => <div key={company.id}><Link className="companyLink" href={`/operator/companies/view/?id=${company.id}`}>{company.name}<Badge count={objects.data?.filter(item => item.organizationId === company.id).reduce((sum, item) => sum + countFor(item.id), 0) ?? 0} /></Link>{objects.data?.filter(item => item.organizationId === company.id).map(item => <Link className="nestedLink" key={item.id} href={`/operator/objects/view/?id=${item.id}`}>{item.name}<Badge count={countFor(item.id)} /></Link>)}</div>)}</>}
        {user?.role === 'Administrator' && <Link href="/admin/">{t.adminTitle}</Link>}
      </nav></aside>
      <main className="main">{children}</main>
    </div>
  </>
}

function Badge({ count }: { count: number }) {
  return count > 0 ? <span className="badge" aria-label={String(count)}>{count}</span> : null
}

function ObjectServiceNav({ objectId, locale, types }: { objectId: string, locale: Locale, types: { type: string, title: Record<string, string> }[] }) {
  const services = useListObjectServicesQuery({ objectId }, { pollingInterval: 15000 })
  return <>{services.data?.map(item => <Link className="serviceNavLink" key={item.id} href={`/services/view/?id=${item.id}`}>
    {localized(types.find(x => x.type === item.type)?.title, locale) || item.type}
  </Link>)}</>
}

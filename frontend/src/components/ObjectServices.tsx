'use client'

import Link from 'next/link'
import { useState } from 'react'
import { useGetServiceTypesQuery, useListObjectServicesQuery, useOrderServiceMutation, useGetObjectAssessmentQuery } from '@/lib/generatedApi'
import { localized, strings } from '@/lib/i18n'
import { useLocale } from './Providers'

export function ObjectServices({ objectId, assessed, canOrder }: { objectId: string, assessed: boolean, canOrder: boolean }) {
  const { locale } = useLocale()
  const t = strings[locale]
  const types = useGetServiceTypesQuery()
  const services = useListObjectServicesQuery({ objectId }, { refetchOnMountOrArgChange: true })
  const assessment = useGetObjectAssessmentQuery({ id: objectId })
  const canOrderNow = assessed || assessment.data?.score !== null && assessment.data?.score !== undefined
  const [order, { isLoading }] = useOrderServiceMutation()
  const [error, setError] = useState('')
  if (types.isLoading || services.isLoading) return <p>{t.loading}</p>
  if (types.isError || services.isError || !types.data || !services.data) return <p className="error">{t.error}</p>
  const orderType = async (type: string) => {
    setError('')
    try {
      await order({ objectId, orderServiceRequest: { type } }).unwrap()
      await services.refetch()
    } catch (value) { setError(apiError(value, t.error)) }
  }
  return <div className="sectionStack">
    {canOrder && <section className="card"><h2>{t.serviceStore}</h2>
      {!canOrderNow && <p className="muted">{t.noAssessment}</p>}
      <div className="serviceGrid">{types.data.map(type => {
        const active = services.data?.some(item => item.type === type.type && !['Approved', 'Rejected'].includes(item.status))
        return <div className="serviceTile" key={type.type}>
          <h3>{localized(type.title, locale)}</h3><p>{localized(type.description, locale)}</p>
          {type.isAvailable ? <button disabled={!canOrderNow || Boolean(active) || isLoading} onClick={() => orderType(type.type)}>{t.order}</button> : <span className="muted">{t.soon}</span>}
        </div>
      })}</div>{error && <p className="error">{error}</p>}
    </section>}
    <section className="card"><h2>{t.services}</h2>
      {services.data.length === 0 ? <p className="muted">{t.noItems}</p> : <div className="serviceList">{services.data.map(item => {
        const definition = types.data?.find(type => type.type === item.type)
        return <Link className="serviceRow" href={`/services/view/?id=${item.id}`} key={item.id}>
          <strong>{localized(definition?.title, locale) || item.type}</strong>
          <span>{statusLabel(item.status, locale, canOrder ? 'Customer' : 'Operator')}</span>
        </Link>
      })}</div>}
    </section>
  </div>
}

export function statusLabel(status: string, locale: 'ru' | 'en', role?: string) {
  const t = strings[locale]
  if (status === 'AwaitingCustomerApproval' && role === 'Operator') return t.awaitingCustomer
  return status in t ? t[status as keyof typeof t] : status
}

export function apiError(value: unknown, fallback: string) {
  if (value && typeof value === 'object' && 'data' in value) {
    const data = value.data
    if (data && typeof data === 'object' && 'detail' in data && typeof data.detail === 'string') return data.detail
  }
  return fallback
}

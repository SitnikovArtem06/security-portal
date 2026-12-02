'use client'

import { useState } from 'react'
import { useRouter } from 'next/navigation'
import { useDevLoginMutation } from '@/lib/generatedApi'
import { startPath, strings } from '@/lib/i18n'
import { useLocale } from '@/components/Providers'

export default function LoginPage() {
  const { locale, setLocale } = useLocale()
  const t = strings[locale]
  const router = useRouter()
  const [login, { isLoading }] = useDevLoginMutation()
  const [error, setError] = useState('')
  const signIn = async (key: 'customer' | 'operator' | 'admin', role: string) => {
    setError('')
    try {
      const result = await login({ devLoginRequest: { userKey: key } }).unwrap()
      sessionStorage.setItem('token', result.token ?? '')
      router.push(startPath(role))
    } catch { setError(t.error) }
  }
  return <main className="center"><section className="loginCard">
    <div className="loginTop"><span className="eyebrow">{t.portal}</span><select aria-label={t.language} value={locale} onChange={e => setLocale(e.target.value as 'ru' | 'en')}><option value="ru">RU</option><option value="en">EN</option></select></div>
    <h1>{t.login}</h1>
    <div className="loginButtons"><button disabled={isLoading} onClick={() => signIn('customer', 'Customer')}>{t.asCustomer}</button><button disabled={isLoading} onClick={() => signIn('operator', 'Operator')}>{t.asOperator}</button><button disabled={isLoading} onClick={() => signIn('admin', 'Administrator')}>{t.asAdmin}</button></div>
    {error && <p className="error">{error}</p>}
  </section></main>
}

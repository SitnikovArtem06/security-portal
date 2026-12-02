'use client'

import { useEffect, useRef, useState } from 'react'
import { useRouter } from 'next/navigation'
import { getToken } from '@/lib/baseApi'
import { useGetMeQuery } from '@/lib/generatedApi'
import { startPath, strings } from '@/lib/i18n'
import { useLocale } from './Providers'

export function AuthGate({ roles, children }: { roles: string[]; children: React.ReactNode }) {
  const router = useRouter()
  const { locale, setLocale } = useLocale()
  const [ready, setReady] = useState(false)
  const syncedUser = useRef<string | null>(null)
  useEffect(() => { setReady(true) }, [])
  const token = ready ? getToken() : null
  const { data: user, isLoading, isError } = useGetMeQuery(undefined, { skip: !token })
  useEffect(() => {
    if (!ready) return
    if (!token || isError) { router.replace('/login/'); return }
    if (user) {
      const preferred = user.preferredLocale === 'en' ? 'en' : 'ru'
      if (syncedUser.current !== user.id) {
        syncedUser.current = user.id
        if (preferred !== locale) setLocale(preferred)
      }
      if (!roles.includes(user.role ?? '')) router.replace(startPath(user.role ?? ''))
    }
  }, [ready, token, isError, user, router, roles, locale, setLocale])
  if (!ready || !token || isLoading || !user || !roles.includes(user.role ?? '')) return <p>{strings[locale].loading}</p>
  return <>{children}</>
}

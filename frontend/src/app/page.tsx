'use client'

import { useEffect, useState } from 'react'
import { useRouter } from 'next/navigation'
import { getToken } from '@/lib/baseApi'
import { useGetMeQuery } from '@/lib/generatedApi'
import { startPath, strings } from '@/lib/i18n'
import { useLocale } from '@/components/Providers'

export default function Home() {
  const router = useRouter()
  const { locale } = useLocale()
  const [ready, setReady] = useState(false)
  useEffect(() => { setReady(true) }, [])
  const token = ready ? getToken() : null
  const { data: user, isError } = useGetMeQuery(undefined, { skip: !token })
  useEffect(() => {
    if (!ready) return
    if (!token || isError) router.replace('/login/')
    else if (user) router.replace(startPath(user.role ?? ''))
  }, [ready, token, isError, user, router])
  return <main className="center"><p>{strings[locale].loading}</p></main>
}

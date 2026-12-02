'use client'

import { AuthGate } from '@/components/AuthGate'
import { AppShell } from '@/components/AppShell'
import { useLocale } from '@/components/Providers'
import { strings } from '@/lib/i18n'

function Content() {
  const { locale } = useLocale()
  const t = strings[locale]
  return <AppShell><div className="pageHeader"><h1>{t.adminTitle}</h1></div><article className="card"><p>{t.adminPlaceholder}</p></article></AppShell>
}

export default function AdminPage() { return <AuthGate roles={['Administrator']}><Content /></AuthGate> }

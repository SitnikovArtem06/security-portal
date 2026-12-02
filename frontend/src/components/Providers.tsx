'use client'

import { createContext, useContext, useEffect, useState } from 'react'
import { Provider } from 'react-redux'
import { store } from '@/lib/store'
import { getLocale } from '@/lib/baseApi'
import type { Locale } from '@/lib/i18n'

const LocaleContext = createContext<{ locale: Locale; setLocale: (value: Locale) => void }>({
  locale: 'ru', setLocale: () => {},
})

export function Providers({ children }: { children: React.ReactNode }) {
  const [locale, setState] = useState<Locale>('ru')
  useEffect(() => { setState(getLocale() === 'en' ? 'en' : 'ru') }, [])
  useEffect(() => { document.documentElement.lang = locale; document.title = locale === 'ru' ? 'Портал защищённости' : 'Security portal' }, [locale])
  const setLocale = (value: Locale) => {
    localStorage.setItem('locale', value)
    setState(value)
  }
  return <Provider store={store}><LocaleContext.Provider value={{ locale, setLocale }}>{children}</LocaleContext.Provider></Provider>
}

export const useLocale = () => useContext(LocaleContext)

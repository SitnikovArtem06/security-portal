import { scoreClass, strings, type Locale } from '@/lib/i18n'

export function Score({ value, locale, large = false }: { value: number | string | null | undefined, locale: Locale, large?: boolean }) {
  if (value === null || value === undefined) return <span className="muted">{strings[locale].notAssessed}</span>
  const score = Number(value)
  return <span className={`score ${scoreClass(score)}${large ? ' scoreLarge' : ''}`}>{strings[locale].score}: {score}/100</span>
}

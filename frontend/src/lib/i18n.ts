export type Locale = 'ru' | 'en'

export const strings = {
  ru: {
    portal: 'Портал защищённости', login: 'Вход',
    asCustomer: 'Войти как заказчик', asOperator: 'Войти как оператор', asAdmin: 'Войти как администратор',
    customer: 'Заказчик', operator: 'Оператор', administrator: 'Администратор',
    objects: 'Объекты защиты', companies: 'Компании', adminTitle: 'Администрирование',
    adminPlaceholder: 'Раздел в разработке', logout: 'Выйти', profile: 'Профиль',
    kind: 'Тип', company: 'Организация', region: 'Регион', noItems: 'Пока нет данных',
    loading: 'Загрузка…', error: 'Не удалось загрузить данные', unauthorized: 'Войдите в систему',
    development: 'Основа портала', seededData: 'Начальные данные', language: 'Язык',
    createObject: 'Создать объект', objectName: 'Название объекта', description: 'Описание',
    save: 'Сохранить', cancel: 'Отмена', open: 'Открыть', notAssessed: 'Не оценён',
    score: 'Защищённость', questionnaire: 'Опросник', submit: 'Отправить ответы',
    retake: 'Пройти опросник заново', required: 'Обязательно', baseValues: 'Базовые величины',
    value: 'Значение', answers: 'Ответы последнего прохождения', submittedAt: 'Дата прохождения',
    noAssessment: 'Опросник ещё не пройден', select: 'Выберите ответ',
    saved: 'Данные сохранены', invalidForm: 'Заполните обязательные поля',
    noOrganization: 'Организация не найдена', back: 'Назад',
    yes: 'Да', no: 'Нет',
    inn: 'ИНН',
    services: 'Услуги', serviceStore: 'Магазин услуг', order: 'Заказать', soon: 'Скоро',
    serviceStatus: 'Статус', Draft: 'В работе у исполнителя',
    AwaitingCustomerApproval: 'Ожидает вашего согласования',
    awaitingCustomer: 'На согласовании у заказчика',
    ReturnedForRevision: 'Возвращено на доработку', Approved: 'Утверждено', Rejected: 'Отклонено',
    comments: 'Комментарии', comment: 'Комментарий', addComment: 'Написать комментарий',
    toDeletedStep: 'К удалённому шагу', toStep: 'К шагу',
    sendToCustomer: 'Отправить на согласование', approve: 'Утвердить',
    returnForRevision: 'Вернуть на доработку', reject: 'Отклонить',
    report: 'Отчёт', uploadReport: 'Загрузить отчёт', download: 'Скачать', remove: 'Удалить',
    steps: 'Шаги плана', addStep: 'Добавить шаг', cost: 'Стоимость', dependency: 'Зависит от',
    noDependency: 'Не зависит', measureType: 'Тип меры',
    Technical: 'Техническая', Organizational: 'Организационная', Legal: 'Правовая',
    budget: 'Бюджет', totalCost: 'Итого по плану', overBudget: 'Превышение бюджета',
    dragHint: 'Перетащите шаг для изменения порядка', confirmDeleteStep: 'Удалить шаг?',
    confirmDeleteFile: 'Удалить файл?', fileTooLarge: 'Файл больше 20 МБ',
    pending: 'Требуют действия', transitionComment: 'Комментарий для возврата или отклонения',
    discussion: 'Обсуждение', currency: '₽', you: 'Вы',
  },
  en: {
    portal: 'Security portal', login: 'Sign in',
    asCustomer: 'Sign in as customer', asOperator: 'Sign in as operator', asAdmin: 'Sign in as administrator',
    customer: 'Customer', operator: 'Operator', administrator: 'Administrator',
    objects: 'Protected objects', companies: 'Companies', adminTitle: 'Administration',
    adminPlaceholder: 'This section is under development', logout: 'Sign out', profile: 'Profile',
    kind: 'Type', company: 'Organization', region: 'Region', noItems: 'No data yet',
    loading: 'Loading…', error: 'Could not load data', unauthorized: 'Please sign in',
    development: 'Portal foundation', seededData: 'Initial data', language: 'Language',
    createObject: 'Create object', objectName: 'Object name', description: 'Description',
    save: 'Save', cancel: 'Cancel', open: 'Open', notAssessed: 'Not assessed',
    score: 'Security score', questionnaire: 'Questionnaire', submit: 'Submit answers',
    retake: 'Retake questionnaire', required: 'Required', baseValues: 'Base values',
    value: 'Value', answers: 'Latest answers', submittedAt: 'Submitted at',
    noAssessment: 'Questionnaire has not been completed', select: 'Select an answer',
    saved: 'Data saved', invalidForm: 'Complete the required fields',
    noOrganization: 'Organization not found', back: 'Back',
    yes: 'Yes', no: 'No',
    inn: 'Tax ID',
    services: 'Services', serviceStore: 'Service catalog', order: 'Order', soon: 'Coming soon',
    serviceStatus: 'Status', Draft: 'With the provider',
    AwaitingCustomerApproval: 'Awaiting your approval',
    awaitingCustomer: 'Awaiting customer approval',
    ReturnedForRevision: 'Returned for revision', Approved: 'Approved', Rejected: 'Rejected',
    comments: 'Comments', comment: 'Comment', addComment: 'Add comment',
    toDeletedStep: 'To deleted step', toStep: 'To step',
    sendToCustomer: 'Send for approval', approve: 'Approve',
    returnForRevision: 'Return for revision', reject: 'Reject',
    report: 'Report', uploadReport: 'Upload report', download: 'Download', remove: 'Remove',
    steps: 'Plan steps', addStep: 'Add step', cost: 'Cost', dependency: 'Depends on',
    noDependency: 'No dependency', measureType: 'Measure type',
    Technical: 'Technical', Organizational: 'Organizational', Legal: 'Legal',
    budget: 'Budget', totalCost: 'Plan total', overBudget: 'Over budget by',
    dragHint: 'Drag a step to change its order', confirmDeleteStep: 'Delete step?',
    confirmDeleteFile: 'Delete file?', fileTooLarge: 'File exceeds 20 MB',
    pending: 'Need action', transitionComment: 'Comment for return or rejection',
    discussion: 'Discussion', currency: 'RUB', you: 'You',
  },
} as const

export function localized(text: Record<string, string> | undefined, locale: Locale) {
  return text?.[locale] || text?.ru || ''
}

export function scoreClass(value: number) {
  if (value < 40) return 'scoreLow'
  if (value < 70) return 'scoreMedium'
  return 'scoreHigh'
}

export function roleLabel(role: string, locale: Locale) {
  const t = strings[locale]
  if (role === 'Customer') return t.customer
  if (role === 'Operator') return t.operator
  return t.administrator
}

export function kindLabel(kind: string, locale: Locale) {
  const labels: Record<string, [string, string]> = {
    WholeOrganization: ['Организация целиком', 'Whole organization'],
    Branch: ['Филиал', 'Branch'],
    InformationSystem: ['Информационная система', 'Information system'],
    AutomatedSystem: ['Автоматизированная система', 'Automated system'],
    Other: ['Другое', 'Other'],
  }
  const pair = labels[kind]
  return pair ? pair[locale === 'ru' ? 0 : 1] : kind
}

export function startPath(role: string) {
  if (role === 'Customer') return '/objects/'
  if (role === 'Operator') return '/operator/companies/'
  return '/admin/'
}

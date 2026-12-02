import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react'

export const getToken = () => typeof window === 'undefined' ? null : sessionStorage.getItem('token')
export const getLocale = () => typeof window === 'undefined' ? 'ru' : (localStorage.getItem('locale') ?? 'ru')

export const baseApi = createApi({
  baseQuery: fetchBaseQuery({
    baseUrl: '',
    prepareHeaders: headers => {
      const token = getToken()
      if (token) headers.set('Authorization', `Bearer ${token}`)
      headers.set('Accept-Language', getLocale())
      return headers
    },
  }),
  endpoints: () => ({}),
})

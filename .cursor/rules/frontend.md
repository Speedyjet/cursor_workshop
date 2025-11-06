
# Cursor Rules — Frontend

- Компоненты React — функциональные, с типами TypeScript.
- Для таблиц используем мемоизацию `useMemo` и колбэки `useCallback`.
- Запросы к API — только через слой `src/api/*`.
- Покрывать изменения минимум одним тестом (React Testing Library) при изменении таблиц/фильтров.

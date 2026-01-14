export const APP_ROUTES = {
    HOME: '/',
    LOGIN: '/auth/login',
    DASHBOARD: {
        ROOT: '/dashboard',
        CHAT: '/dashboard/chat',
        DOCUMENTS: '/dashboard/documents',
        SETTINGS: {
            ROOT: '',
            WORKSPACES: '/dashboard/settings/workspaces',
            USERS: '/dashboard/settings/users',
        },
    },
} as const;
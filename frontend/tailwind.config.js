/** @type {import('tailwindcss').Config} */
export default {
    content: [
        "./index.html",
        "./src/**/*.{js,ts,jsx,tsx}",
    ],
    theme: {
        extend: {
            colors: {
                'whatsapp-green': '#00a884',
                'whatsapp-dark': '#111b21',
                'whatsapp-panel': '#202c33',
                'whatsapp-incoming': '#202c33',
                'whatsapp-outgoing': '#005c4b',
                'ticket-red': '#ce0018',
                'ticket-dark': '#333333',
                'gray-bg': '#f5f5f5',
            }
        },
    },
    plugins: [],
}

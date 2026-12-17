import React, { useState, useEffect, useRef } from 'react';
import { Send, Image, List, MoreVertical, Search, Paperclip, Smile, Users, ShoppingCart, DollarSign, FileText, CreditCard, LogOut, ChevronLeft, ChevronRight, Menu, Home, Palette } from 'lucide-react';
import axios from 'axios';
import { Routes, Route, Navigate, useNavigate } from 'react-router-dom';
import MessageBubble from './components/MessageBubble';
import TicketEdenredLogo from './components/TicketEdenredLogo';
import LoginPage from './pages/LoginPage';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5251/api';
const API_URL = `${API_BASE_URL}/messages`;
const USER_ID = 'fd5b4686-5547-4272-80f7-4360f8d67dcb';

const WELCOME_MESSAGES = {
    users: {
        text: 'Bem-vindo ao canal de Usuários. Em que posso ajudar?',
        buttons: ['Consultar Cartão', 'Consultar Saldo', 'Consultar Entrega', 'Consultar Elegibilidade']
    },
    orders: {
        text: 'Bem-vindo ao canal de Pedidos. Como posso auxiliar hoje?',
        buttons: ['Credenciamento', 'Status de Entrega', 'Cancelar Pedido', 'Solicitar via de Cartão']
    },
    finance: {
        text: 'Bem-vindo ao canal Financeiro. Qual a sua dúvida?',
        buttons: ['Consultar Saldo', 'Consultar Cartão', 'Segunda Via de NF']
    },
    logistics: {
        text: 'Bem-vindo ao canal de Logística. O que você precisa?',
        buttons: ['Rastrear Entrega', 'Reprogramar Entrega', 'Cancelar Entrega', 'Consultar NF']
    },
    logout: {
        text: 'Você selecionou Sair. Deseja realmente encerrar a sessão?',
        buttons: ['Confirmar Sair', 'Cancelar']
    }
};

const THEMES = {
    default: {
        name: 'Padrão',
        bg: 'bg-gray-50',
        sidebarBg: 'bg-white',
        headerBg: 'bg-white',
        text: 'text-gray-700',
        accent: 'bg-ticket-red',
        accentText: 'text-ticket-red',
        border: 'border-gray-200',
        bubbleUser: 'bg-ticket-red text-white',
        bubbleBot: 'bg-white text-gray-800 border border-gray-100',
    },
    dark: {
        name: 'Escuro',
        bg: 'bg-gray-900',
        sidebarBg: 'bg-gray-800',
        headerBg: 'bg-gray-800',
        text: 'text-gray-200',
        accent: 'bg-red-600',
        accentText: 'text-red-400',
        border: 'border-gray-700',
        bubbleUser: 'bg-red-700 text-white',
        bubbleBot: 'bg-gray-700 text-gray-200 border border-gray-600',
    },
    lightblue: {
        name: 'Azul Claro',
        bg: 'bg-slate-50',
        sidebarBg: 'bg-white',
        headerBg: 'bg-white',
        text: 'text-slate-700',
        accent: 'bg-sky-500',
        accentText: 'text-sky-500',
        border: 'border-slate-200',
        bubbleUser: 'bg-sky-500 text-white',
        bubbleBot: 'bg-white text-slate-800 border border-slate-100',
    }
};

function App() {
    const [isAuthenticated, setIsAuthenticated] = useState(!!localStorage.getItem('token'));
    const [user, setUser] = useState(JSON.parse(localStorage.getItem('user') || 'null'));
    const navigate = useNavigate();

    const [messages, setMessages] = useState([]);
    const [inputText, setInputText] = useState('');
    const [isSidebarCollapsed, setIsSidebarCollapsed] = useState(false);
    const [currentTheme, setCurrentTheme] = useState('default');
    const [showThemeMenu, setShowThemeMenu] = useState(false);
    const [selectedMenuItem, setSelectedMenuItem] = useState('users');
    const [chatBorderColor, setChatBorderColor] = useState('border-blue-400');
    const [isLoading, setIsLoading] = useState(false);
    const messagesEndRef = useRef(null);
    const loadingTimeoutRef = useRef(null);

    const theme = THEMES[currentTheme];

    const currentUserId = user?.userId || USER_ID;

    const fetchMessages = async () => {
        if (!isAuthenticated) return;
        try {
            const response = await axios.get(`${API_URL}?userId=${currentUserId}&subject=${selectedMenuItem}`, {
                headers: { Authorization: `Bearer ${localStorage.getItem('token')}` }
            });
            setMessages(response.data);

            if (response.data.length > 0) {
                const lastMessage = response.data[response.data.length - 1];
                if (!lastMessage.isUser) {
                    setIsLoading(false);
                    if (loadingTimeoutRef.current) {
                        clearTimeout(loadingTimeoutRef.current);
                        loadingTimeoutRef.current = null;
                    }
                }
            }
        } catch (error) {
            console.error('Error fetching messages:', error);
            if (error.response?.status === 401) handleLogout();
        }
    };

    const handleLoginSuccess = (userData) => {
        setUser(userData);
        setIsAuthenticated(true);
        navigate('/chat');
    };

    const handleLogout = () => {
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        setIsAuthenticated(false);
        setUser(null);
        navigate('/login');
    };

    useEffect(() => {
        if (isAuthenticated) {
            fetchMessages();
            const interval = setInterval(fetchMessages, 2000);
            return () => clearInterval(interval);
        }
    }, [selectedMenuItem, isAuthenticated]);

    useEffect(() => {
        scrollToBottom();
    }, [messages]);

    const scrollToBottom = () => {
        messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
    };

    const handleSendMessage = async (e, forcedText = null) => {
        if (e && e.preventDefault) e.preventDefault();
        const textToSend = forcedText || inputText;
        if (!textToSend || !textToSend.trim()) return;

        try {
            setIsLoading(true);
            if (loadingTimeoutRef.current) clearTimeout(loadingTimeoutRef.current);
            loadingTimeoutRef.current = setTimeout(() => {
                setIsLoading(false);
            }, 30000);

            await axios.post(API_URL, {
                userId: currentUserId,
                subject: selectedMenuItem,
                type: 'text',
                content: textToSend
            }, {
                headers: { Authorization: `Bearer ${localStorage.getItem('token')}` }
            });
            if (!forcedText) setInputText('');
            fetchMessages();
        } catch (error) {
            console.error('Error sending message:', error);
            setIsLoading(false);
            if (error.response?.status === 401) handleLogout();
        }
    };

    const sendDemoMessage = async (type, content) => {
        try {
            await axios.post(API_URL, {
                userId: currentUserId,
                subject: selectedMenuItem,
                type,
                content
            }, {
                headers: { Authorization: `Bearer ${localStorage.getItem('token')}` }
            });
            fetchMessages();
        } catch (error) {
            console.error('Error sending demo message:', error);
            if (error.response?.status === 401) handleLogout();
        }
    };

    const sidebarItems = [
        { type: 'users', icon: Users, label: 'Usuários', color: 'border-blue-400' },
        { type: 'orders', icon: ShoppingCart, label: 'Pedidos', color: 'border-green-400' },
        { type: 'finance', icon: DollarSign, label: 'Financeiro', color: 'border-yellow-400' },
        { type: 'logistics', icon: FileText, label: 'Logística', color: 'border-purple-400' },
        { type: 'logout', icon: LogOut, label: 'Sair', color: 'border-red-400' },
    ];

    const handleMenuClick = (item) => {
        setSelectedMenuItem(item.type);
        setChatBorderColor(item.color);
        // messages will be fetched by the useEffect watching selectedMenuItem
    };

    // Obter mensagens a serem exibidas (mensagens do banco + boas vindas se vazio)
    const displayMessages = messages.length > 0 ? messages : (
        selectedMenuItem && WELCOME_MESSAGES[selectedMenuItem] ? [
            {
                id: 'welcome',
                type: 'button',
                content: {
                    text: WELCOME_MESSAGES[selectedMenuItem].text,
                    buttons: WELCOME_MESSAGES[selectedMenuItem].buttons
                },
                isUser: false,
                timestamp: new Date().toISOString()
            }
        ] : []
    );

    return (
        <Routes>
            <Route path="/login" element={<LoginPage onLoginSuccess={handleLoginSuccess} />} />
            <Route
                path="/chat"
                element={
                    isAuthenticated ? (
                        <div className={`flex h-screen font-sans overflow-hidden ${theme.bg} ${theme.text}`}>


                            {/* Desktop/Tablet Sidebar (Hidden on Mobile) */}
                            <div
                                className={`hidden md:flex flex-col items-center py-4 shadow-sm z-20 transition-all duration-300 relative ${theme.sidebarBg} ${theme.border} border-r ${isSidebarCollapsed ? 'w-20' : 'w-64'
                                    }`}
                            >
                                {/* Logo Area */}
                                <div className="mb-8 flex justify-center w-full px-2 overflow-hidden">
                                    {isSidebarCollapsed ? (
                                        <div className={`w-8 h-8 rounded-full ${theme.accent} flex items-center justify-center text-white font-bold text-xs`}>T</div>
                                    ) : (
                                        <TicketEdenredLogo />
                                    )}
                                </div>

                                {/* Menu Items */}
                                <div className="flex-1 w-full space-y-2 px-2">
                                    {sidebarItems.map((item, idx) => (
                                        <div
                                            key={idx}
                                            onClick={() => item.type === 'logout' ? handleLogout() : handleMenuClick(item)}
                                            className={`flex items-center cursor-pointer group rounded-lg p-2 transition-colors ${selectedMenuItem === item.type ? 'bg-gray-100 dark:bg-gray-700' : ''} ${currentTheme === 'dark' ? 'hover:bg-gray-700' : 'hover:bg-gray-100'} ${isSidebarCollapsed ? 'justify-center' : 'px-4'}`}
                                            title={isSidebarCollapsed ? item.label : ''}
                                        >
                                            <div className={`p-1 ${selectedMenuItem === item.type ? 'text-ticket-red' : (currentTheme === 'dark' ? 'text-gray-400 group-hover:text-white' : 'text-gray-400 group-hover:text-gray-600')}`}>
                                                <item.icon size={22} />
                                            </div>

                                            {!isSidebarCollapsed && (
                                                <span className={`ml-3 text-sm font-medium transition-opacity duration-200 ${selectedMenuItem === item.type ? theme.accentText : (currentTheme === 'dark' ? 'text-gray-300' : 'text-gray-600')}`}>
                                                    {item.label}
                                                </span>
                                            )}
                                        </div>
                                    ))}
                                </div>

                                {/* Collapse Toggle */}
                                <button
                                    onClick={() => setIsSidebarCollapsed(!isSidebarCollapsed)}
                                    className={`absolute bottom-4 -right-3 w-6 h-6 rounded-full flex items-center justify-center shadow-sm z-30 ${theme.sidebarBg} ${theme.border} border ${currentTheme === 'dark' ? 'hover:bg-gray-700' : 'hover:bg-gray-50'}`}
                                >
                                    {isSidebarCollapsed ? <ChevronRight size={14} /> : <ChevronLeft size={14} />}
                                </button>
                            </div>

                            {/* Main Content Area */}
                            <div className="flex-1 flex flex-col h-full w-full relative">

                                {/* Header */}
                                <div className={`h-[60px] md:h-[70px] border-b flex items-center justify-between px-4 md:px-8 shadow-sm shrink-0 ${theme.headerBg} ${theme.border}`}>
                                    <div className="flex items-center gap-2 md:gap-4">
                                        {/* Mobile Logo Only */}
                                        <div className="md:hidden">
                                            <div className={`w-8 h-8 rounded-full ${theme.accent} flex items-center justify-center text-white font-bold text-xs`}>T</div>
                                        </div>

                                        <h1 className={`text-lg md:text-2xl font-bold truncate ${currentTheme === 'dark' ? 'text-white' : 'text-gray-800'}`}>Atendimento IA</h1>
                                        <span className={`text-xs md:text-sm hidden sm:inline ${currentTheme === 'dark' ? 'text-gray-400' : 'text-gray-500'}`}>| IA BackOffice</span>
                                    </div>

                                    <div className="flex items-center gap-4">
                                        {/* Theme Switcher */}
                                        <div className="relative">
                                            <button
                                                onClick={() => setShowThemeMenu(!showThemeMenu)}
                                                className={`p-2 rounded-full transition-colors ${currentTheme === 'dark' ? 'hover:bg-gray-700 text-gray-300' : 'hover:bg-gray-100 text-gray-600'}`}
                                                title="Mudar Tema"
                                            >
                                                <Palette size={20} />
                                            </button>

                                            {showThemeMenu && (
                                                <div className={`absolute right-0 mt-2 w-32 rounded-lg shadow-lg py-1 z-50 border ${theme.headerBg} ${theme.border}`}>
                                                    {Object.entries(THEMES).map(([key, t]) => (
                                                        <button
                                                            key={key}
                                                            className={`w-full text-left px-4 py-2 text-sm flex items-center gap-2 ${currentTheme === 'dark' ? 'hover:bg-gray-700 text-gray-200' : 'hover:bg-gray-100 text-gray-700'}`}
                                                            onClick={() => {
                                                                setCurrentTheme(key);
                                                                setShowThemeMenu(false);
                                                            }}
                                                        >
                                                            <div className={`w-3 h-3 rounded-full ${t.accent}`}></div>
                                                            {t.name}
                                                        </button>
                                                    ))}
                                                </div>
                                            )}
                                        </div>

                                        <div className="text-right hidden md:block">
                                            <p className={`text-sm font-bold ${currentTheme === 'dark' ? 'text-gray-200' : 'text-gray-700'}`}>Olá, Administrador</p>
                                            <p className="text-xs text-green-600">Online</p>
                                        </div>
                                        <div className={`w-8 h-8 md:w-10 md:h-10 rounded-full overflow-hidden border-2 ${currentTheme === 'dark' ? 'border-gray-600 bg-gray-700' : 'border-ticket-red bg-gray-200'}`}>
                                            <img src="https://api.dicebear.com/7.x/avataaars/svg?seed=Admin&mouth=smile&skin=light" alt="Perfil" />
                                        </div>
                                    </div>
                                </div>

                                {/* Chat Container */}
                                <div className={`flex-1 flex overflow-hidden p-0 md:p-6 pb-[60px] md:pb-6 relative ${theme.bg}`}>

                                    <div className={`flex-1 md:rounded-xl shadow-none md:shadow-md overflow-hidden flex flex-col border-0 md:border-2 relative h-full ${theme.sidebarBg} ${currentTheme === 'default' || currentTheme === 'lightblue' ? chatBorderColor : theme.border}`}>

                                        {/* Chat Header inside card */}
                                        <div className={`p-3 md:p-4 border-b flex justify-between items-center shrink-0 ${theme.headerBg} ${theme.border}`}>
                                            <div className="flex items-center gap-3">
                                                <div className={`w-8 h-8 md:w-10 md:h-10 rounded-full border overflow-hidden ${currentTheme === 'dark' ? 'bg-gray-700 border-gray-600' : 'bg-red-50 border-red-100'}`}>
                                                    <img src="https://api.dicebear.com/7.x/avataaars/svg?seed=SupportAgent&mouth=smile&skin=light" alt="Bot" />
                                                </div>
                                                <div>
                                                    <h3 className={`font-bold text-sm md:text-base ${currentTheme === 'dark' ? 'text-white' : 'text-gray-800'}`}>Assistente Virtual</h3>
                                                    <p className="text-[10px] md:text-xs text-green-500">Online agora</p>
                                                </div>
                                            </div>
                                        </div>

                                        {/* Messages Area */}
                                        <div className={`flex-1 overflow-y-auto p-4 space-y-4 ${currentTheme === 'dark' ? 'bg-gray-900/50' : 'bg-gray-50/50'}`}>
                                            {displayMessages.map((msg) => (
                                                <MessageBubble key={msg.id} message={msg} theme={theme} onAction={(val) => handleSendMessage(null, val)} />
                                            ))}
                                            {isLoading && (
                                                <div className="flex justify-start">
                                                    <div className={`max-w-[80%] rounded-2xl p-3 shadow-sm rounded-bl-none ${currentTheme === 'dark' ? 'bg-gray-800 text-gray-300' : 'bg-white text-gray-600'}`}>
                                                        <div className="flex items-center gap-2">
                                                            <div className="flex gap-1">
                                                                <span className="w-1.5 h-1.5 bg-gray-400 rounded-full animate-bounce"></span>
                                                                <span className="w-1.5 h-1.5 bg-gray-400 rounded-full animate-bounce [animation-delay:0.2s]"></span>
                                                                <span className="w-1.5 h-1.5 bg-gray-400 rounded-full animate-bounce [animation-delay:0.4s]"></span>
                                                            </div>
                                                            <span className="text-xs italic">Digitando...</span>
                                                        </div>
                                                    </div>
                                                </div>
                                            )}
                                            <div ref={messagesEndRef} />
                                        </div>

                                        {/* Desktop Input Area */}
                                        <div className={`p-3 md:p-4 border-t shrink-0 mb-[60px] md:mb-0 ${theme.headerBg} ${theme.border}`}>
                                            <form className="flex gap-2 md:gap-4 items-center" onSubmit={handleSendMessage}>
                                                <div className={`flex gap-1 md:gap-2 ${currentTheme === 'dark' ? 'text-gray-500' : 'text-gray-400'}`}>
                                                    <button type="button" onClick={() => sendDemoMessage('text', 'Mostre-me uma imagem')} title="Demo: Imagem" className={`transition-colors p-1 ${currentTheme === 'dark' ? 'hover:text-white' : 'hover:text-ticket-red'}`}><Image size={20} /></button>
                                                    <button type="button" onClick={() => sendDemoMessage('text', 'Mostre-me uma lista')} title="Demo: Lista" className={`transition-colors p-1 ${currentTheme === 'dark' ? 'hover:text-white' : 'hover:text-ticket-red'}`}><List size={20} /></button>
                                                    <button type="button" className={`hidden sm:block transition-colors p-1 ${currentTheme === 'dark' ? 'hover:text-white' : 'hover:text-ticket-red'}`}><Paperclip size={20} /></button>
                                                </div>
                                                <input
                                                    type="text"
                                                    className={`flex-1 rounded-full px-4 py-2 text-sm focus:outline-none focus:ring-2 transition-all ${currentTheme === 'dark' ? 'bg-gray-700 text-white placeholder-gray-400 focus:ring-red-500' : 'bg-gray-100 text-gray-700 placeholder-gray-400 focus:ring-ticket-red/20'}`}
                                                    placeholder="Digite sua mensagem..."
                                                    value={inputText}
                                                    onChange={(e) => setInputText(e.target.value)}
                                                />
                                                <button
                                                    type="submit"
                                                    className={`p-2 rounded-full transition-all ${inputText.trim() ? `${theme.accent} text-white shadow-md hover:opacity-90` : 'bg-gray-200 text-gray-400'}`}
                                                    disabled={!inputText.trim()}
                                                >
                                                    <Send size={18} />
                                                </button>
                                            </form>
                                            <div className="text-center mt-2 hidden md:block">
                                                <p className={`text-[10px] ${currentTheme === 'dark' ? 'text-gray-500' : 'text-gray-400'}`}>Ticket Edenred © 2026 - Todos os direitos reservados</p>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                {/* Mobile Bottom Navigation (Fixed) */}
                                <div className={`md:hidden fixed bottom-0 left-0 right-0 border-t h-[60px] flex justify-around items-center px-2 z-50 shadow-lg ${theme.headerBg} ${theme.border}`}>
                                    {sidebarItems.slice(0, 5).map((item, idx) => (
                                        <button
                                            key={idx}
                                            onClick={() => item.type === 'logout' ? handleLogout() : handleMenuClick(item)}
                                            className={`flex flex-col items-center justify-center w-full h-full ${selectedMenuItem === item.type ? theme.accentText : (currentTheme === 'dark' ? 'text-gray-400' : 'text-gray-400')}`}
                                        >
                                            <item.icon size={22} />
                                            <span className="text-[10px] mt-1 font-medium">{item.label}</span>
                                        </button>
                                    ))}
                                </div>

                            </div>
                        </div>
                    ) : <Navigate to="/login" />
                }
            />
            <Route path="*" element={<Navigate to={isAuthenticated ? "/chat" : "/login"} />} />
        </Routes>
    );
}

export default App;

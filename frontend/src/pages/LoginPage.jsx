import React, { useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { Mail, Lock, ChevronRight, ArrowLeft, RefreshCw, CheckCircle2 } from 'lucide-react';
import axios from 'axios';
import TicketEdenredLogo from '../components/TicketEdenredLogo';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5251/api';
const API_AUTH_URL = `${API_BASE_URL}/auth`;

const LoginPage = ({ onLoginSuccess }) => {
    const [view, setView] = useState('login'); // login, forgot, verify, reset, success
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [code, setCode] = useState('');
    const [newPassword, setNewPassword] = useState('');
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState('');

    const handleLogin = async (e) => {
        e.preventDefault();
        setIsLoading(true);
        setError('');
        try {
            const response = await axios.post(`${API_AUTH_URL}/login`, { email, password });
            localStorage.setItem('token', response.data.token);
            localStorage.setItem('user', JSON.stringify(response.data));
            onLoginSuccess(response.data);
        } catch (err) {
            setError(err.response?.data || 'Erro ao realizar login. Tente novamente.');
        } finally {
            setIsLoading(false);
        }
    };

    const handleForgot = async (e) => {
        e.preventDefault();
        setIsLoading(true);
        setError('');
        try {
            await axios.post(`${API_AUTH_URL}/forgot-password`, { email });
            setView('verify');
        } catch (err) {
            setError(err.response?.data || 'Erro ao processar solicitação.');
        } finally {
            setIsLoading(false);
        }
    };

    const handleVerify = async (e) => {
        e.preventDefault();
        setIsLoading(true);
        setError('');
        try {
            await axios.post(`${API_AUTH_URL}/confirm-code`, { email, code });
            setView('reset');
        } catch (err) {
            setError(err.response?.data || 'Código inválido.');
        } finally {
            setIsLoading(false);
        }
    };

    const handleReset = async (e) => {
        e.preventDefault();
        setIsLoading(true);
        setError('');
        try {
            await axios.post(`${API_AUTH_URL}/reset-password`, { email, code, newPassword });
            setView('success');
        } catch (err) {
            setError(err.response?.data || 'Erro ao redefinir senha.');
        } finally {
            setIsLoading(false);
        }
    };

    const variants = {
        enter: { x: 20, opacity: 0 },
        center: { x: 0, opacity: 1 },
        exit: { x: -20, opacity: 0 }
    };

    return (
        <div className="min-h-screen bg-[#f8f9fa] flex items-center justify-center p-4 font-sans">
            {/* Background Decorative Elements */}
            <div className="fixed top-0 left-0 w-full h-full overflow-hidden -z-10">
                <div className="absolute top-[-10%] right-[-10%] w-[40%] h-[40%] bg-ticket-red/5 rounded-full blur-3xl"></div>
                <div className="absolute bottom-[-10%] left-[-10%] w-[40%] h-[40%] bg-blue-500/5 rounded-full blur-3xl"></div>
            </div>

            <motion.div
                initial={{ y: 20, opacity: 0 }}
                animate={{ y: 0, opacity: 1 }}
                className="w-full max-w-[420px] bg-white rounded-2xl shadow-xl shadow-gray-200/50 overflow-hidden border border-gray-100"
            >
                <div className="p-8">
                    <div className="flex justify-center mb-8">
                        <TicketEdenredLogo width={180} />
                    </div>

                    <AnimatePresence mode="wait">
                        {view === 'login' && (
                            <motion.div key="login" variants={variants} initial="enter" animate="center" exit="exit">
                                <h2 className="text-2xl font-bold text-gray-800 mb-2">Bem-vindo ao Eva Chat!</h2>
                                <p className="text-gray-500 mb-8 text-sm">Acesse sua conta para continuar.</p>

                                <form onSubmit={handleLogin} className="space-y-5">
                                    <div>
                                        <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-2">E-mail</label>
                                        <div className="relative">
                                            <Mail className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={18} />
                                            <input
                                                type="email"
                                                required
                                                className="w-full bg-gray-50 border border-gray-100 rounded-xl py-3 pl-10 pr-4 text-sm focus:outline-none focus:ring-2 focus:ring-ticket-red/20 focus:border-ticket-red transition-all"
                                                placeholder="exemplo@ticket.com"
                                                value={email}
                                                onChange={(e) => setEmail(e.target.value)}
                                            />
                                        </div>
                                    </div>

                                    <div>
                                        <div className="flex justify-between mb-2">
                                            <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider">Senha</label>
                                            <button
                                                type="button"
                                                onClick={() => setView('forgot')}
                                                className="text-xs font-semibold text-ticket-red hover:underline"
                                            >
                                                Esqueceu a senha?
                                            </button>
                                        </div>
                                        <div className="relative">
                                            <Lock className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={18} />
                                            <input
                                                type="password"
                                                required
                                                className="w-full bg-gray-50 border border-gray-100 rounded-xl py-3 pl-10 pr-4 text-sm focus:outline-none focus:ring-2 focus:ring-ticket-red/20 focus:border-ticket-red transition-all"
                                                placeholder="••••••••"
                                                value={password}
                                                onChange={(e) => setPassword(e.target.value)}
                                            />
                                        </div>
                                    </div>

                                    {error && <p className="text-xs text-red-500 bg-red-50 p-3 rounded-lg border border-red-100">{error}</p>}

                                    <button
                                        type="submit"
                                        disabled={isLoading}
                                        className="w-full bg-ticket-red text-white py-3 rounded-xl font-bold shadow-lg shadow-ticket-red/30 hover:shadow-ticket-red/40 active:scale-[0.98] transition-all flex items-center justify-center gap-2 group"
                                    >
                                        {isLoading ? <RefreshCw className="animate-spin" size={20} /> : (
                                            <>Entrar <ChevronRight className="group-hover:translate-x-1 transition-transform" size={20} /></>
                                        )}
                                    </button>
                                </form>
                            </motion.div>
                        )}

                        {view === 'forgot' && (
                            <motion.div key="forgot" variants={variants} initial="enter" animate="center" exit="exit">
                                <button onClick={() => setView('login')} className="flex items-center gap-2 text-gray-400 hover:text-gray-600 mb-6 transition-colors text-sm">
                                    <ArrowLeft size={16} /> Voltar para o login
                                </button>
                                <h2 className="text-2xl font-bold text-gray-800 mb-2">Recuperar Senha</h2>
                                <p className="text-gray-500 mb-8 text-sm">Enviaremos um código de 6 dígitos para o seu e-mail.</p>

                                <form onSubmit={handleForgot} className="space-y-6">
                                    <div>
                                        <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-2">E-mail</label>
                                        <div className="relative">
                                            <Mail className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={18} />
                                            <input
                                                type="email"
                                                required
                                                className="w-full bg-gray-50 border border-gray-100 rounded-xl py-3 pl-10 pr-4 text-sm focus:outline-none focus:ring-2 focus:ring-ticket-red/20 focus:border-ticket-red transition-all"
                                                placeholder="exemplo@ticket.com"
                                                value={email}
                                                onChange={(e) => setEmail(e.target.value)}
                                            />
                                        </div>
                                    </div>

                                    {error && <p className="text-xs text-red-500 bg-red-50 p-3 rounded-lg border border-red-100">{error}</p>}

                                    <button
                                        type="submit"
                                        disabled={isLoading}
                                        className="w-full bg-gray-800 text-white py-3 rounded-xl font-bold shadow-lg shadow-gray-800/20 hover:bg-gray-900 active:scale-[0.98] transition-all flex items-center justify-center gap-2"
                                    >
                                        {isLoading ? <RefreshCw className="animate-spin" size={20} /> : 'Enviar Código'}
                                    </button>
                                </form>
                            </motion.div>
                        )}

                        {view === 'verify' && (
                            <motion.div key="verify" variants={variants} initial="enter" animate="center" exit="exit">
                                <h2 className="text-2xl font-bold text-gray-800 mb-2">Verificar E-mail</h2>
                                <p className="text-gray-500 mb-8 text-sm">Digite o código enviado para <b>{email}</b>.</p>

                                <form onSubmit={handleVerify} className="space-y-6">
                                    <div className="flex justify-center gap-3">
                                        <input
                                            type="text"
                                            maxLength={6}
                                            required
                                            className="w-full text-center tracking-[1em] font-mono bg-gray-50 border border-gray-100 rounded-xl py-4 text-2xl focus:outline-none focus:ring-2 focus:ring-ticket-red/20 focus:border-ticket-red transition-all"
                                            placeholder="000000"
                                            value={code}
                                            onChange={(e) => setCode(e.target.value)}
                                        />
                                    </div>

                                    {error && <p className="text-xs text-red-500 bg-red-50 p-3 rounded-lg border border-red-100">{error}</p>}

                                    <button
                                        type="submit"
                                        disabled={isLoading}
                                        className="w-full bg-ticket-red text-white py-3 rounded-xl font-bold shadow-lg shadow-ticket-red/30 active:scale-[0.98] transition-all flex items-center justify-center gap-2"
                                    >
                                        {isLoading ? <RefreshCw className="animate-spin" size={20} /> : 'Verificar Código'}
                                    </button>
                                </form>
                            </motion.div>
                        )}

                        {view === 'reset' && (
                            <motion.div key="reset" variants={variants} initial="enter" animate="center" exit="exit">
                                <h2 className="text-2xl font-bold text-gray-800 mb-2">Nova Senha</h2>
                                <p className="text-gray-500 mb-8 text-sm">Crie uma nova senha segura para sua conta.</p>

                                <form onSubmit={handleReset} className="space-y-6">
                                    <div>
                                        <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-2">Nova Senha</label>
                                        <div className="relative">
                                            <Lock className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" size={18} />
                                            <input
                                                type="password"
                                                required
                                                className="w-full bg-gray-50 border border-gray-100 rounded-xl py-3 pl-10 pr-4 text-sm focus:outline-none focus:ring-2 focus:ring-ticket-red/20 focus:border-ticket-red transition-all"
                                                placeholder="••••••••"
                                                value={newPassword}
                                                onChange={(e) => setNewPassword(e.target.value)}
                                            />
                                        </div>
                                    </div>

                                    {error && <p className="text-xs text-red-500 bg-red-50 p-3 rounded-lg border border-red-100">{error}</p>}

                                    <button
                                        type="submit"
                                        disabled={isLoading}
                                        className="w-full bg-ticket-red text-white py-3 rounded-xl font-bold shadow-lg shadow-ticket-red/30 active:scale-[0.98] transition-all flex items-center justify-center gap-2"
                                    >
                                        {isLoading ? <RefreshCw className="animate-spin" size={20} /> : 'Redefinir Senha'}
                                    </button>
                                </form>
                            </motion.div>
                        )}

                        {view === 'success' && (
                            <motion.div key="success" variants={variants} initial="enter" animate="center" exit="exit" className="text-center">
                                <div className="flex justify-center mb-4">
                                    <div className="w-16 h-16 bg-green-100 text-green-600 rounded-full flex items-center justify-center">
                                        <CheckCircle2 size={32} />
                                    </div>
                                </div>
                                <h2 className="text-2xl font-bold text-gray-800 mb-2">Tudo pronto!</h2>
                                <p className="text-gray-500 mb-8 text-sm">Sua senha foi redefinida com sucesso.</p>

                                <button
                                    onClick={() => setView('login')}
                                    className="w-full bg-gray-800 text-white py-3 rounded-xl font-bold shadow-lg shadow-gray-800/20 hover:bg-gray-900 active:scale-[0.98] transition-all"
                                >
                                    Fazer Login
                                </button>
                            </motion.div>
                        )}
                    </AnimatePresence>
                </div>

                <div className="bg-gray-50 p-6 border-t border-gray-100 text-center">
                    <p className="text-[10px] text-gray-400 uppercase tracking-widest font-semibold italic">Ticket Edenred © 2026</p>
                </div>
            </motion.div>
        </div>
    );
};

export default LoginPage;

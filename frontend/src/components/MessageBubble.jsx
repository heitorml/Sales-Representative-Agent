import React from 'react';
import TextMessage from './templates/TextMessage';
import ImageMessage from './templates/ImageMessage';
import ListMessage from './templates/ListMessage';
import ButtonsMessage from './templates/ButtonsMessage';

const MessageBubble = ({ message, theme, onAction }) => {
    const isUser = message.isUser;

    const renderContent = () => {
        switch (message.type) {
            case 'text':
                return <TextMessage content={message.content} />;
            case 'image':
                return <ImageMessage content={message.content} />;
            case 'list':
                return <ListMessage content={message.content} />;
            case 'button':
                return <ButtonsMessage content={message.content} onAction={onAction} />;
            default:
                // Handle generic/system messages (like 'users', 'orders' types) as text
                return <TextMessage content={String(message.content)} />;
        }
    };

    return (
        <div className={`flex ${isUser ? 'justify-end' : 'justify-start'} mb-2`}>
            <div
                className={`max-w-[70%] rounded-lg p-3 shadow-sm relative ${isUser ? `${theme.bubbleUser} rounded-tr-none` : `${theme.bubbleBot} rounded-tl-none`
                    }`}
            >
                {renderContent()}
                <div className={`text-[10px] text-right mt-1 ml-2 flex items-center justify-end gap-1 opacity-70`}>
                    {new Date(message.timestamp).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
                    {isUser && (
                        <span className={`flex translate-y-[1px] ${message.isRead ? 'text-blue-400' : 'text-gray-400 opacity-60'}`}>
                            {message.isRead ? (
                                <svg width="16" height="11" viewBox="0 0 16 11" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <path d="M15 1L5.5 10L1 5.5" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" />
                                    <path d="M11 1L6.5 5.5" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" />
                                </svg>
                            ) : (
                                <svg width="11" height="11" viewBox="0 0 16 11" fill="none" xmlns="http://www.w3.org/2000/svg">
                                    <path d="M15 1L5.5 10L1 5.5" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" />
                                </svg>
                            )}
                        </span>
                    )}
                </div>
            </div>
        </div>
    );
};

export default MessageBubble;

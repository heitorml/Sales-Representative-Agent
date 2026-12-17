import React from 'react';

const ButtonsMessage = ({ content, onAction }) => {
    const { text, buttons } = content;

    return (
        <div>
            <p className="text-[#111b21] mb-3">{text}</p>
            <div className="flex flex-col gap-2">
                {buttons.map((btn, index) => (
                    <button
                        key={index}
                        onClick={() => onAction && onAction(btn)}
                        className="bg-white text-[#00a884] py-2 px-4 rounded shadow-sm border border-gray-100 font-medium hover:bg-gray-50 transition-colors"
                    >
                        {btn}
                    </button>
                ))}
            </div>
        </div>
    );
};

export default ButtonsMessage;

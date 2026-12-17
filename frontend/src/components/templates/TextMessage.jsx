import React from 'react';

const TextMessage = ({ content }) => {
    return (
        <p className="text-inherit text-[14.2px] leading-[19px] whitespace-pre-wrap break-words">
            {content}
        </p>
    );
};

export default TextMessage;

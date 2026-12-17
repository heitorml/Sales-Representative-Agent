import React from 'react';

const ImageMessage = ({ content }) => {
    // If content is object with url/caption, or just string url
    const url = typeof content === 'string' ? content : content.url;
    const caption = typeof content === 'object' ? content.caption : null;

    const isSafeUrl = (url) => {
        if (!url) return false;
        const lowerUrl = url.toLowerCase();
        return lowerUrl.startsWith('http://') ||
            lowerUrl.startsWith('https://') ||
            lowerUrl.startsWith('data:image/');
    };

    const safeUrl = isSafeUrl(url) ? url : 'about:blank';

    return (
        <div className="rounded overflow-hidden">
            <img src={safeUrl} alt="Shared" className="max-w-full h-auto rounded-lg mb-1" />
            {caption && <p className="text-[#111b21] text-[14.2px]">{caption}</p>}
        </div>
    );
};

export default ImageMessage;

import React from 'react';

const ListMessage = ({ content }) => {
    const { title, items } = content;

    return (
        <div className="min-w-[200px]">
            <div className="border-b border-gray-100 pb-2 mb-2">
                <h4 className="font-medium text-[#111b21]">{title || 'Options'}</h4>
            </div>
            <ul className="space-y-2">
                {items.map((item, index) => (
                    <li key={index} className="py-2 px-3 hover:bg-gray-50 cursor-pointer rounded text-[#00a884] text-center border border-gray-100">
                        {item}
                    </li>
                ))}
            </ul>
        </div>
    );
};

export default ListMessage;

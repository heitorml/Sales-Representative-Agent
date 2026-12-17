import React from 'react';

const TicketEdenredLogo = ({ className = "" }) => {
    return (
        <div className={`flex items-center gap-2 ${className}`}>
            {/* Ticket Circle */}
            <div className="relative w-8 h-8 md:w-10 md:h-10">
                <div className="absolute inset-0 bg-ticket-red rounded-full flex items-center justify-center">
                    <span className="text-white font-bold text-[10px] md:text-xs">Ticket</span>
                </div>
                <div className="absolute top-0 right-[-2px] text-ticket-red text-[6px]">®</div>
            </div>

            {/* Divider Line */}
            <div className="h-6 w-[1px] bg-ticket-red mx-1"></div>

            {/* Edenred Circle */}
            <div className="relative w-8 h-8 md:w-10 md:h-10">
                <div className="absolute inset-0 bg-ticket-red rounded-full flex items-center justify-center">
                    <span className="text-white font-bold text-[8px] md:text-[10px]">Edenred</span>
                </div>
            </div>
        </div>
    );
};

export default TicketEdenredLogo;

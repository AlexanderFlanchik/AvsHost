interface ChatItem {
    messageId: string;
    uploadSessionId: string;
    content: string;
}

export interface ChatMessage extends ChatItem {
    role: string;        
}

export interface ServiceMessage extends ChatItem {    
    messageType: "add" | "remove" | "update";
    status: string;        
}
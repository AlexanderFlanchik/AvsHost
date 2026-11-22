<template>
<ModalDialog ref="contentAgentDlgRef"
    title="Content Agent"
    :showFooter="false"
    :hide-cancel-button="true"
    dialog-width="520px"
    dialog-height="100vh"
    dialog-position="right">
    <div class="content-agent-chat-wrapper">
        <div class="button-bar">
            <button class="clear-button" @click="clearChat">Clear Chat</button>
            <button class="close-button" @click="close">Close</button>
        </div>
        <ChatContainer :chatItems="model.chatItems" />
        <div class="new-message-container">
            <textarea v-model="model.newMessage" placeholder="Type your message..." rows="3"></textarea>
            <button class="send-button" @click="sendMessage">Send</button>
        </div>
    </div>
</ModalDialog>
</template>
<script setup lang="ts">
import { inject, onMounted, reactive, ref } from 'vue';
import ModalDialog from '../ModalDialog.vue';
import { ChatMessage, ServiceMessage } from './ChatItems.ts';
import { API_CLIENT, CHAT_AGENT_SERVICE } from '../../common/diKeys';
import ChatContainer from './ChatContainer.vue';
import { ContentFile } from '../../common/ContentFile.ts';

interface ContentAgentProps {
    uploadSessionId: string;
    onFileGenerated: (files: ContentFile[]) => void;
}

const props = defineProps<ContentAgentProps>();
const contentAgentDlgRef = ref<InstanceType<typeof ModalDialog> | null>(null);
const model = reactive({
    chatItems: [] as (ChatMessage | ServiceMessage)[],
    newMessage: ''
});

type AgentMessage = {
    messageType: 'add' | 'remove' | 'update';
    payload: any;
}

type GeneratedFile = {
    fileName: string;
    size: number;
}

type UploadCompletedMessage = {
    messageId: string;
    uploadSessionId: string;
    destinationPath: string;
    files: GeneratedFile[];
}

const sessionKey = `contentAgentSession_${props.uploadSessionId}`;
const chatAgentService = inject(CHAT_AGENT_SERVICE)!;
const apiClient = inject(API_CLIENT)!;

onMounted(() => {
    const existingChatItems: (ChatMessage | ServiceMessage)[] = localStorage.getItem(sessionKey)
        ? JSON.parse(localStorage.getItem(sessionKey)!)
        : []; 

    for (const item of existingChatItems) {
        model.chatItems.push(item);
    }

    chatAgentService.subscribe((item: ServiceMessage) => {
        console.log('Received message from chat agent service:', item);
        switch (item.messageType) {
            case 'add':
                console.log('adding item:');
                console.log(item);                
                model.chatItems.push(item);
                break;
            case 'remove':
                console.log('removing item:');
                console.log(item);
                const index = model.chatItems.findIndex(chatItem =>
                    'messageId' in chatItem && chatItem.messageId === item.messageId);
                if (index !== -1) {
                    model.chatItems.splice(index, 1);
                }
                break;
            case 'update':
                {
                    console.log('updating item:');
                    console.log(item);
                    const index = model.chatItems.findIndex(m => 'messageId' in m && m.messageId === item.messageId);
                    if (index !== -1) {
                        model.chatItems[index] = item;
                    }
                }
        }
    });

    chatAgentService.subscribeUploadCompleted((item: UploadCompletedMessage) => {
        console.log('Received upload completed message from chat agent service:', item);
        const files = item.files;
        const newFiles = [];
        model.chatItems.push({
            role: 'Assistant',
            content: `Upload completed. ${files.length} files generated.`,
        } as unknown as ServiceMessage);

        for (const file of files) {
            const newFile = new ContentFile(
                null, // id
                file.fileName, 
                item.destinationPath, 
                true, 
                file.size / 1024, // size
                true,
                false,
                new Date(), // upload date
                null,
                undefined);

            newFiles.push(newFile);
        }

        props.onFileGenerated(newFiles);
    });
});

const sendMessage = async () => {
    if (model.newMessage.trim() === '') {
        return;
    }
    
    model.chatItems.push({
        role: 'user',
        content: model.newMessage,
    } as ChatMessage);

    console.log(model.chatItems);
    const chatMessages = model.chatItems.filter(m => typeof m != undefined && 'role' in m) as ChatMessage[];
    const chatPayload = chatMessages.map(m => `${m.role}: ${m.content}`).join('\n');
    
    const newMessage = {
        userInstructions: chatPayload,
        uploadSessionId: props.uploadSessionId,    
    };

    await apiClient.postAsync('api/contentagent/publish', newMessage);   
    model.newMessage = '';
};

const clearChat = () => {
    model.chatItems = [];
    localStorage.removeItem(sessionKey);
};

const open = () => {
    contentAgentDlgRef.value?.open();
};

const close = () => {
    contentAgentDlgRef.value?.close();
};

defineExpose({
    open
});
</script>
<style scoped>
 .content-agent-chat-wrapper {
    display: flex;
    flex-direction: column;
    height: calc(100vh - 100px);
    padding: 12px 14px 14px;
    gap: 10px;
    background: #eef5ff;
 }

 .button-bar {
    display: flex;
    justify-content: flex-end;
    gap: 5px;
 }

 .close-button {
    width: auto;
    padding: 9px 18px;
    border-radius: 9px;
    border: 1px solid #7ca4eb;
    background: rgba(255, 255, 255, 0.12);
    color: #2d6be9;
    font-weight: 600;
    font-size: 15px;
    cursor: pointer;
 }

 .new-message-container {
    margin-top: auto;
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 6px 8px 6px 12px;
    border-radius: 10px;
    border: 1px solid #8aa9eb;
    background: rgba(255, 255, 255, 0.25);
 }

 .new-message-container textarea {
    flex: 1;
    width: 100%;
    min-height: 42px;
    max-height: 140px;
    border: none;
    background: transparent;
    resize: none;
    padding: 10px 0 8px;
    font: inherit;
    font-size: 16px;
    color: #1f2a37;
    box-sizing: border-box;
    outline: none;
 }

 .new-message-container textarea::placeholder {
    color: #7d8aa8;
 }

 .send-button {
    flex-shrink: 0;
    width: 74px;
    height: 42px;
    border: none;
    border-radius: 9px;
    background: linear-gradient(180deg, #2d73eb 0%, #245fe3 100%);
    color: white;
    font-weight: 700;
    font-size: 15px;
    cursor: pointer;
 }
 .clear-button {
    width: auto;
    padding: 9px 18px;
    border-radius: 9px;
    border: 1px solid #7ca4eb;
    background: rgba(255, 255, 255, 0.12);
    color: #2d6be9;
    font-weight: 600;
    font-size: 15px;
    cursor: pointer;
 }
</style>
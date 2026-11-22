<template>
    <div class="chat-container">
        <div class="chat-item assistant-message">
            <div class="chat-item-inner assistant">
                <span class="role">Assistant</span>
                <span class="content">What content do you need for your site?</span>
            </div>
        </div>
        <div class="chat-item" v-if="props.chatItems.length > 0" v-for="(item, index) in props.chatItems" :key="index">
           <div v-if="isChatMessage(item)" :class="['chat-item-inner', getMessageClass((item as ChatMessage).role)]">
               <span class="role">{{ (item as ChatMessage).role }}</span>
               <span class="content">{{ (item as ChatMessage).content }}</span>
           </div>
           <div v-else :class="['chat-item-inner', 'service']">
               <span class="status-icon" v-if="(item as ServiceMessage).status === 'in-progress'">⏳</span>
               <span class="status-icon" v-if="(item as ServiceMessage).status === 'error'">❌</span>
               <span class="status-icon" v-if="(item as ServiceMessage).status === 'success'">✅</span>
               <span class="content">{{ (item as ServiceMessage).content }}</span>
           </div>
        </div>
    </div>
</template>
<script setup lang="ts">
import { ChatMessage, ServiceMessage } from './ChatItems';
    interface ChatContainerProps {
        chatItems: (ChatMessage | ServiceMessage)[];
    }

    const props = defineProps<ChatContainerProps>();
    const isChatMessage = (item: ChatMessage | ServiceMessage): boolean => {
        return 'role' in item && 'content' in item;
    }

    const getMessageClass = (role: string): string => {
        switch (role.toLowerCase()) {
            case 'user':
                return 'user';
            case 'assistant':
                return 'assistant';
            default:
                return 'system';
        }
    }
</script>
<style scoped>
 .chat-container {
    display: flex;
    flex-direction: column;
    flex: 1;
    width: 100%;
    gap: 12px;
    overflow: auto;
    padding: 0 4px 0 0;
    background: transparent;
 }
 .chat-item {
    display: flex;
 }
 .chat-item-inner {
    display: flex;
    flex-direction: column;
    max-width: 92%;
    padding: 10px 14px;
    border-radius: 12px;
    border: 1px solid transparent;
 }
 .chat-item-inner.assistant {
    background: rgba(255, 255, 255, 0.35);
    border-color: #dfe8ff;
 }
 .chat-item-inner.user {
    margin-left: auto;
    background: #dff5ff;
    border-color: #bae6fd;
 }
 .chat-item-inner.system,
 .chat-item-inner.service {
    background: rgba(255, 255, 255, 0.25);
    border-color: #e3ebff;
 }
 .role {
    font-size: 12px;
    line-height: 1.2;
    font-weight: 700;
    letter-spacing: 0.08em;
    text-transform: uppercase;
    margin-bottom: 4px;
 }
 .chat-item-inner.assistant .role {
    color: #3f6fe9;
 }
 .chat-item-inner.user .role {
    color: #0f766e;
 }
 .chat-item-inner.system .role,
 .chat-item-inner.service .role {
    color: #4f5d75;
 }
 .content {
    white-space: pre-wrap;
    line-height: 1.5;
    color: #1f2a37;
    font-size: 16px;
 }
 .status-icon {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    margin-bottom: 4px;
    font-size: 14px;
 }
</style>

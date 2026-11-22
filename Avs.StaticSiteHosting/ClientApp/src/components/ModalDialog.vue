<script setup lang="ts">
 import { onMounted, reactive } from 'vue';
 
 export interface ModalDialogProps {
    title?: string;
    okLabel?: string;
    cancelLabel?: string;
    ok?: () => any;
    onClose?: () => void;
    dialogWidth?: string;
    dialogHeight?: string;
    dialogPosition?: 'center' | 'right';
    showFooter?: boolean;
    hideCancelButton?: boolean;
 } 
 
 const props = withDefaults(defineProps<ModalDialogProps>(), {
    showFooter: true
 });
 const model = reactive<{ isOpen: boolean, dialogWidth: string, dialogHeight: string, dialogPosition: 'center' | 'right', showFooter: boolean, hideCancelButton: boolean }>({
    isOpen: false,
    dialogWidth: "450px",
    dialogHeight: "auto",
    dialogPosition: 'center',
    showFooter: true,
    hideCancelButton: false
 });

 const close = () => {
    props.onClose && props.onClose();
    model.isOpen = false;
 };

 const open = () => model.isOpen = true;
 const clickOk = () => {
    model.isOpen = props.ok ? !props.ok() : false;
};

onMounted(() => {
   if (props.dialogWidth) {
     model.dialogWidth = props.dialogWidth;
   }

   if (props.dialogHeight) {
    model.dialogHeight = props.dialogHeight;
   }

   if (props.dialogPosition) {
    model.dialogPosition = props.dialogPosition;
   }

   model.showFooter = props.showFooter;
   model.hideCancelButton = props.hideCancelButton ?? false;
});

 defineExpose({ close, open });

</script>
<template>
    <div v-if="model.isOpen" class="modal-dialog-wrapper">
        <div class="modal-dialog-container" ref="dialogContainerRef" :class="{ 'modal-dialog-right': model.dialogPosition === 'right' }" :style="{ width: model.dialogWidth, height: model.dialogHeight }">
            <div class="modal-dialog-header">
                {{ props.title }}
            </div>
            <div class="modal-dialog-content">
                <slot></slot>
            </div>
            <div v-if="model.showFooter" class="modal-dialog-footer">
                <button v-if="props.ok" class="btn btn-primary" @click="clickOk">{{ props.okLabel ? props.okLabel : "OK" }}</button> &nbsp;
                <button class="btn btn-default" v-if="!model.hideCancelButton" @click="close">{{ props.cancelLabel ? props.cancelLabel : "Cancel" }}</button>
            </div>
        </div>
    </div>
</template>
<style scoped>
    .modal-dialog-header {
        background-color: navy;
        color: white;
        padding: 10px 14px;
        line-height: 16px;
        font-size: 16px;
        font-weight: 600;
    }

    .modal-dialog-wrapper {
        position: fixed;
        z-index: 9998;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        display: flex;
        justify-content: center;
        align-items: center;
        background-color: rgba(0.5, 0.5, 0.5, 0.5);
    }

    .modal-dialog-container {
        display: flex;
        flex-direction: column;
        border: 1px solid navy;
        margin: 24px auto;
        background-color: #fff;
        border-radius: 2px;
        box-shadow: 0 2px 8px rgba(0, 0, 0, 0.33);
        box-sizing: border-box;
        max-height: calc(100vh - 48px);
        overflow: hidden;
    }

    .modal-dialog-container.modal-dialog-right {
        margin: 0 0 0 auto;
        border-radius: 0;
        box-shadow: -10px 0 24px rgba(0, 0, 0, 0.18);
        width: min(520px, 100vw - 24px);
        max-height: 100vh;
    }

    .modal-dialog-content {
        padding: 5px;
        flex: 1 1 auto;
        min-height: 0;
        overflow: auto;
    }

    .modal-dialog-footer {
        flex-shrink: 0;
        padding-top: 5px;
        padding-bottom: 5px;
        margin-top: 5px;
        border-top: 1px solid navy;
        text-align: right;
        display: flex;
        justify-content: right;
        padding-right: 5px;
        gap: 1px;
    }
</style>
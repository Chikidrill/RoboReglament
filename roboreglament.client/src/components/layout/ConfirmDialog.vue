<script setup lang="ts">
import { ref, watch } from 'vue'
import { confirmationMessage, resolveConfirmation } from '@/composables/useConfirmDialog'

const dialog = ref<HTMLDialogElement>()

watch(confirmationMessage, message => {
  const element = dialog.value
  if (!element) return

  if (message && !element.open) element.showModal()
  if (!message && element.open) element.close()
}, { flush: 'post' })

function finish(confirmed: boolean) {
  dialog.value?.close()
  resolveConfirmation(confirmed)
}
</script>

<template>
  <dialog ref="dialog"
          class="confirm-dialog"
          aria-labelledby="confirm-dialog-title"
          aria-describedby="confirm-dialog-message"
          @cancel.prevent="finish(false)">
    <h2 id="confirm-dialog-title">Подтверждение действия</h2>
    <p id="confirm-dialog-message">{{ confirmationMessage }}</p>

    <div class="confirm-dialog__actions">
      <button type="button" class="btn btn-outline" autofocus @click="finish(false)">
        Отмена
      </button>
      <button type="button" class="btn btn-primary" @click="finish(true)">
        Подтвердить
      </button>
    </div>
  </dialog>
</template>

<style scoped>
.confirm-dialog {
  width: min(100% - 32px, 460px);
  padding: 24px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-lg);
  color: var(--color-text);
}

.confirm-dialog::backdrop {
  background: rgb(18 24 42 / 55%);
}

.confirm-dialog h2 {
  margin: 0;
  font-size: 20px;
}

.confirm-dialog p {
  margin-block: 12px 24px;
  line-height: 1.5;
  overflow-wrap: anywhere;
}

.confirm-dialog__actions {
  display: flex;
  flex-wrap: wrap;
  justify-content: flex-end;
  gap: 8px;
}
</style>

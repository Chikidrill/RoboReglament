import { computed, onScopeDispose, shallowRef } from 'vue'

interface Confirmation {
  message: string
  resolve: (confirmed: boolean) => void
  owner: symbol
}

const pending = shallowRef<Confirmation>()

export const confirmationMessage = computed(() => pending.value?.message)

export function resolveConfirmation(confirmed: boolean) {
  const request = pending.value
  pending.value = undefined
  request?.resolve(confirmed)
}

export function useConfirmDialog() {
  const owner = Symbol()

  onScopeDispose(() => {
    if (pending.value?.owner === owner) resolveConfirmation(false)
  })

  return (message: string): Promise<boolean> => {
    if (pending.value) return Promise.resolve(false)

    return new Promise(resolve => {
      pending.value = { message, resolve, owner }
    })
  }
}

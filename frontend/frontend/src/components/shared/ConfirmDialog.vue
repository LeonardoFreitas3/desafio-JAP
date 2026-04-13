<script setup lang="ts">
defineProps<{
  message: string
}>()

const emit = defineEmits<{
  confirm: []
  cancel: []
}>()
</script>

<template>
  <div class="dialog-backdrop">
    <div class="dialog-card">
      <p>{{ message }}</p>
      <div class="dialog-actions">
        <button class="btn btn-secondary" @click="emit('cancel')">Cancelar</button>
        <button class="btn btn-danger" @click="emit('confirm')">Confirmar</button>
      </div>
    </div>
  </div>
</template>
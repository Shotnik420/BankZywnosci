<script setup lang="ts">
import { computed } from 'vue';
import type { PowiadomienieDto } from '@/types/api';
import { formatujDate } from '@/utils/formatters';

const props = defineProps<{
  powiadomienia: PowiadomienieDto[];
}>();

const emit = defineEmits<{
  markRead: [id: string];
  markAllRead: [];
}>();

const nieprzeczytaneLiczba = computed(
  () => props.powiadomienia.filter((n) => !n.przeczytane).length,
);
</script>

<template>
  <div class="card">
    <div class="topbar" style="margin-bottom: 12px">
      <h2 style="margin: 0">
        Powiadomienia
        <span
          v-if="nieprzeczytaneLiczba > 0"
          class="badge status-3"
          style="margin-left: 6px"
        >
          {{ nieprzeczytaneLiczba }} nowe
        </span>
      </h2>
      <button
        v-if="nieprzeczytaneLiczba > 0"
        type="button"
        class="btn-sm btn-outline"
        @click="emit('markAllRead')"
      >
        Oznacz wszystkie jako przeczytane
      </button>
    </div>

    <p v-if="powiadomienia.length === 0" class="muted">Brak powiadomień.</p>

    <div
      v-for="n in powiadomienia"
      :key="n.id"
      :class="['notif-item', { 'notif-unread': !n.przeczytane }]"
    >
      <div>
        <span :class="['badge', 'notif-typ-' + n.typ]" style="margin-right: 6px">
          {{ n.typ === 'Edycja' ? 'Edycja zapotrzebowania' : 'Zmiana statusu' }}
        </span>
        <span class="muted">{{ formatujDate(n.dataUtworzenia) }}</span>
        <div style="margin-top: 6px">{{ n.tresc }}</div>
      </div>
      <button
        v-if="!n.przeczytane"
        type="button"
        class="btn-sm btn-info"
        @click="emit('markRead', n.id)"
      >
        Przeczytane
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue';
import type { OdrzucenieZapotrzebowaniaDto, ZapotrzebowanieDto } from '@/types/api';

const props = defineProps<{
  zapotrzebowanie: ZapotrzebowanieDto | null;
}>();

const emit = defineEmits<{
  close: [];
  confirm: [id: string, payload: OdrzucenieZapotrzebowaniaDto];
}>();

const powod = ref('');

watch(
  () => props.zapotrzebowanie,
  (item) => {
    if (item) {
      powod.value = '';
    }
  },
);

function submit() {
  if (!props.zapotrzebowanie) return;
  emit('confirm', props.zapotrzebowanie.id, { powod: powod.value });
}
</script>

<template>
  <div v-if="zapotrzebowanie" class="modal-backdrop" @click.self="emit('close')">
    <div class="modal">
      <h3>Odrzucenie zapotrzebowania</h3>
      <p class="muted">
        <strong>{{ zapotrzebowanie.odbiorca }}</strong> — kategoria
        <strong>{{ zapotrzebowanie.kategoria }}</strong> ({{ zapotrzebowanie.ilosc }} szt.)
      </p>

      <form class="form-grid" style="max-width: none" @submit.prevent="submit">
        <div>
          <label>Powód odrzucenia</label>
          <textarea
            v-model="powod"
            rows="3"
            placeholder="np. Brak towaru na stanie magazynowym"
            required
          />
        </div>

        <div class="modal-footer">
          <button type="button" class="btn-outline" @click="emit('close')">Anuluj</button>
          <button type="submit" class="btn-danger">Odrzuć zapotrzebowanie</button>
        </div>
      </form>
    </div>
  </div>
</template>

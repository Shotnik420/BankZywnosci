<script setup lang="ts">
import { computed, ref, watch } from 'vue';
import type { KategoriaDto, ProduktDto, PrzyjecieDaruDto } from '@/types/api';
import { getDzisIso } from '@/utils/formatters';

const props = defineProps<{
  kategorie: KategoriaDto[];
  produkty: ProduktDto[];
}>();

const emit = defineEmits<{
  submit: [payload: PrzyjecieDaruDto, onSuccess: () => void];
}>();

const nazwa = ref('');
const kategoria = ref('');
const ilosc = ref(10);
const dataWaznosci = ref('');
const dzisIso = getDzisIso();

watch(
  () => props.kategorie,
  (list) => {
    if (list.length > 0 && !kategoria.value) {
      kategoria.value = list[0].nazwa;
    }
  },
  { immediate: true },
);

const unikalneNazwyProduktow = computed(() =>
  [...new Set(props.produkty.map((p) => p.nazwa))].sort(),
);

function resetForm() {
  nazwa.value = '';
  ilosc.value = 10;
  dataWaznosci.value = '';
}

function submit() {
  emit(
    'submit',
    {
      nazwa: nazwa.value,
      kategoria: kategoria.value,
      ilosc: ilosc.value,
      dataWaznosci: dataWaznosci.value ? dataWaznosci.value : null,
    },
    resetForm,
  );
}
</script>

<template>
  <div class="card">
    <h2>Przyjęcie darów na stan magazynowy</h2>
    <p class="muted" style="margin-top: -6px; margin-bottom: 14px">
      Dodaj nowy produkt lub uzupełnij istniejącą partię (jeśli nazwa, kategoria i data ważności są takie same).
    </p>

    <form class="two-col" style="max-width: 760px" @submit.prevent="submit">
      <div class="form-grid" style="max-width: none">
        <div>
          <label>Nazwa produktu</label>
          <input
            v-model="nazwa"
            list="istniejace-produkty"
            placeholder="np. Ryż biały 1kg lub Makaron pełnoziarnisty 500g"
            required
          />
          <datalist id="istniejace-produkty">
            <option v-for="n in unikalneNazwyProduktow" :key="n" :value="n" />
          </datalist>
        </div>

        <div>
          <label>Kategoria</label>
          <select v-model="kategoria" required>
            <option v-for="k in kategorie" :key="k.id" :value="k.nazwa">
              {{ k.nazwa }}
            </option>
          </select>
        </div>
      </div>

      <div class="form-grid" style="max-width: none">
        <div>
          <label>Ilość przyjęta (szt.)</label>
          <input v-model.number="ilosc" type="number" min="1" required />
        </div>

        <div>
          <label>Data ważności (opcjonalnie)</label>
          <input v-model="dataWaznosci" type="date" :min="dzisIso" />
        </div>

        <div>
          <button type="submit">Przyjmij dar na stan</button>
        </div>
      </div>
    </form>
  </div>
</template>

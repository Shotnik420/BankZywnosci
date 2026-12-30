<script setup lang="ts">
    import { ref, onMounted, computed } from 'vue';

    const emit = defineEmits<{
    utylizacjaWykonana: [];
    }>();

    interface Powiadomienie {
    id: string;
    zapotrzebowanieId?: string;
    typ: string;
    tresc: string;
    przeczytane: boolean;
    dataUtworzenia: string;
    }

    const utylizacje = ref<Powiadomienie[]>([]);
    const ladowanie = ref(false);

    const aktywneUtylizacje = computed(() =>
    utylizacje.value.filter(p => !p.przeczytane)
    );

    const pobierzUtylizacje = async () => {
    ladowanie.value = true;
    try {
    const res = await fetch('/api/powiadomienia', {
    credentials: 'include'
    });
    if (res.ok) {
    const wszystkie: Powiadomienie[] = await res.json();
    utylizacje.value = wszystkie.filter(p => p.typ === 'Utylizacja');
    }
    } catch (err) {
    console.error('Błąd pobierania zleceń utylizacji:', err);
    } finally {
    ladowanie.value = false;
    }
    };

    const oznaczJakoWykonane = async (id: string) => {
    try {
    const res = await fetch(`/api/powiadomienia/${id}/potwierdz-utylizacje`, {
    method: 'POST',
    credentials: 'include'
    });
    if (res.ok) {
    utylizacje.value = utylizacje.value.filter(p => p.id !== id);
    emit('utylizacjaWykonana');
    }
    } catch (err) {
    console.error('Błąd potwierdzania utylizacji:', err);
    }
    };

    onMounted(() => {
    pobierzUtylizacje();
    });

    defineExpose({ pobierzUtylizacje });
</script>

<template>
    <div class="card">
        <div style="display: flex; justify-content: space-between; align-items: center;">
            <h3 style="margin: 0;">Utylizacje przypisane do realizacji (Panel Magazyniera)</h3>
            <button type="button" class="btn-outline btn-sm" @click="pobierzUtylizacje">
                Odśwież
            </button>
        </div>

        <div v-if="ladowanie" class="muted" style="margin-top: 12px;">
            Ładowanie zleceń...
        </div>

        <div v-else-if="aktywneUtylizacje.length === 0" class="muted" style="margin-top: 12px;">
            Nie masz obecnie przypisanych zleceń utylizacji.
        </div>

        <ul v-else class="utylizacje-list">
            <li v-for="u in aktywneUtylizacje" :key="u.id" class="utylizacja-item">
                <div>
                    <div class="utylizacja-tresc">{{ u.tresc }}</div>
                    <div class="muted" style="font-size: 0.8rem; margin-top: 4px;">
                        Zlecono: {{ new Date(u.dataUtworzenia).toLocaleString('pl-PL') }}
                    </div>
                </div>
                <button type="button"
                        class="secondary btn-sm"
                        @click="oznaczJakoWykonane(u.id)">
                    Oznacz jako wykonane
                </button>
            </li>
        </ul>
    </div>
</template>

<style scoped>
    .utylizacje-list {
        list-style: none;
        padding: 0;
        margin: 12px 0 0 0;
        display: flex;
        flex-direction: column;
        gap: 8px;
    }

    .utylizacja-item {
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: 12px;
        padding: 12px;
        background-color: #ffebee;
        border-left: 4px solid #e53935;
        border-radius: 6px;
    }

    .utylizacja-tresc {
        font-weight: 500;
        color: #222222;
    }
</style>
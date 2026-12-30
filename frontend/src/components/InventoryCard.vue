<script setup lang="ts">
    import type { ProduktDto } from '@/types/api';
    import { czyKrotkaData, formatujDateKrotka } from '@/utils/formatters';

    defineProps<{
    produkty: ProduktDto[];
    }>();

    const czyPrzeterminowany = (data?: string | null): boolean => {
    if (!data) return false;
    const dzis = new Date();
    dzis.setHours(0, 0, 0, 0);
    const d = new Date(data);
    d.setHours(0, 0, 0, 0);
    return d <= dzis;
    };
</script>

<template>
    <div class="card">
        <h2>Aktualny stan magazynowy (źródło dla algorytmu FEFO)</h2>
        <table>
            <thead>
                <tr>
                    <th>Kategoria</th>
                    <th>Produkt</th>
                    <th>Ilość na stanie</th>
                    <th>Data ważności</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="p in produkty" :key="p.id">
                    <td>
                        <span class="badge cat-badge">{{ p.kategoria }}</span>
                    </td>
                    <td>
                        <strong>{{ p.nazwa }}</strong>
                    </td>
                    <td>{{ p.iloscNaStanie }} szt.</td>
                    <td>
                        <span v-if="p.dataWaznosci && czyPrzeterminowany(p.dataWaznosci)"
                              class="badge exp-expired">
                            {{ formatujDateKrotka(p.dataWaznosci) }} (przeterminowany)
                        </span>
                        <span v-else-if="p.dataWaznosci"
                              :class="['badge', czyKrotkaData(p.dataWaznosci) ? 'exp-soon' : 'exp-ok']">
                            {{ formatujDateKrotka(p.dataWaznosci) }}
                            <template v-if="czyKrotkaData(p.dataWaznosci)">
                                (priorytet FEFO)
                            </template>
                        </span>
                        <span v-else class="muted">Bez terminu</span>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<style scoped>
    .exp-expired {
        background-color: #ffebee;
        color: #c62828;
        border: 1px solid #ef5350;
        font-weight: 600;
    }
</style>
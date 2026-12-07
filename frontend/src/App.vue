<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { getHealth } from './services/api'

type ApiStatus = 'loading' | 'online' | 'offline'

const status = ref<ApiStatus>('loading')

const label = computed(() => {
  if (status.value === 'loading') return 'Verificando a API...'
  return status.value === 'online' ? 'API online' : 'API fora do ar'
})

async function checkApi() {
  status.value = 'loading'
  status.value = (await getHealth()) ? 'online' : 'offline'
}

onMounted(checkApi)
</script>

<template>
  <q-layout view="hHh lpR fFf">
    <q-header elevated>
      <q-toolbar>
        <q-toolbar-title>Life Dashboard</q-toolbar-title>
      </q-toolbar>
    </q-header>

    <q-page-container>
      <q-page class="tw:flex tw:items-center tw:justify-center tw:p-6">
        <q-card class="tw:w-full tw:max-w-sm">
          <q-card-section class="tw:flex tw:items-center tw:gap-3">
            <q-spinner v-if="status === 'loading'" color="primary" size="24px" />
            <q-icon
              v-else
              :name="status === 'online' ? 'check_circle' : 'error'"
              :color="status === 'online' ? 'positive' : 'negative'"
              size="24px"
            />
            <span class="text-subtitle1">{{ label }}</span>
          </q-card-section>

          <q-card-actions align="right">
            <q-btn
              flat
              color="primary"
              label="Verificar de novo"
              :loading="status === 'loading'"
              @click="checkApi"
            />
          </q-card-actions>
        </q-card>
      </q-page>
    </q-page-container>
  </q-layout>
</template>

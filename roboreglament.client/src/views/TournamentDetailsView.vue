
<script setup lang="ts">
import { computed, ref, watch, nextTick } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import CoachApplicationPanel from '@/components/tournaments/CoachApplicationPanel.vue'
import { useAuthStore } from '@/stores/auth'
import { getTournamentById } from '@/api/tournaments'
import type { Tournament } from '@/types/tournament'
import TournamentResultsPanel from '@/components/tournaments/TournamentResultsPanel.vue'
import {
  formatTournamentDateRange,
  formatDateTime,
  getTournamentStatus,
} from '@/utils/tournament'

import TournamentSchedulePanel from '@/components/tournaments/TournamentSchedulePanel.vue'
const route = useRoute()
const router = useRouter()


const authStore = useAuthStore()

if (!authStore.isInitialized) {
  void authStore.initialize()
}

const isCoach = computed(() =>
  authStore.user?.roles.includes('Coach') ?? false,
)


const tournament = ref<Tournament | null>(null)
const isLoading = ref(true)
const error = ref('')

const statusInfo = computed(() =>
  tournament.value
    ? getTournamentStatus(tournament.value)
    : { label: '', tone: 'gray' },
)

const canApply = computed(() =>
  tournament.value?.status === 'Registration' &&
  statusInfo.value.label === 'Регистрация открыта',
)

const hasSchedule = computed(() =>
  tournament.value !== null && tournament.value.status !== 'Draft',
)

const hasResults = computed(() =>
  tournament.value?.status === 'InProgress' || tournament.value?.status === 'Completed',
)

const tabs = computed(() => [
  { id: 'overview', label: 'О турнире' },
  { id: 'disciplines', label: 'Дисциплины' },
  ...(hasSchedule.value ? [{ id: 'schedule', label: 'Расписание' }] : []),
  ...(hasResults.value ? [{ id: 'results', label: 'Результаты' }] : []),
])

const activeTab = computed(() =>
  tabs.value.find(tab => route.hash === `#${tab.id}`)?.id ?? 'overview',
)

function selectTab(id: string) {
  void router.push({ hash: id === 'overview' ? '' : `#${id}` })
}

async function loadTournament(
  idParam: unknown,
  signal: AbortSignal,
) {
  tournament.value = null
  error.value = ''
  isLoading.value = true

  const id = typeof idParam === 'string'
    ? Number(idParam)
    : NaN

  if (!Number.isInteger(id) || id <= 0) {
    error.value = 'Некорректный идентификатор турнира.'
    isLoading.value = false
    return
  }

  try {
    const loaded = await getTournamentById(id, signal)
    if (!signal.aborted) tournament.value = loaded
  } catch (err) {
    if (!signal.aborted) {
      error.value =
        err instanceof Error
          ? err.message
          : 'Не удалось загрузить турнир.'
    }
  } finally {
    if (!signal.aborted) {
      isLoading.value = false
    }
  }
}

watch(
  () => route.params.id,
  (id, _oldId, onCleanup) => {
    const controller = new AbortController()

    onCleanup(() => controller.abort())

    void loadTournament(id, controller.signal)
  },
  { immediate: true },
)

watch(tournament, async current => {
  if (!current) return

  const target = route.hash === '#participation'
    ? 'participation'
    : activeTab.value !== 'overview' ? 'tournament-sections' : null

  if (target) {
    await nextTick()
    if (tournament.value === current) {
      document.getElementById(target)?.scrollIntoView()
    }
  }
})

</script>

<template>
  <section class="tournament-details">
    <RouterLink to="/tournaments" class="tournament-details__back">
      ← Все турниры
    </RouterLink>

    <div v-if="isLoading" class="details-message" role="status">
      Загрузка турнира...
    </div>

    <div v-else-if="error" class="details-message" role="alert">
      {{ error }}
    </div>

    <template v-else-if="tournament">
      <div class="tournament-details__hero">
        <span class="details-status"
              :class="`details-status--${statusInfo.tone}`">
          {{ statusInfo.label }}
        </span>

        <h1>{{ tournament.name }}</h1>

        <p class="tournament-details__location">
          ⌖ {{ tournament.location || 'Место не указано' }}
        </p>

        <p class="tournament-details__dates">
          {{
 formatTournamentDateRange(
            tournament.startDate,
            tournament.endDate,
          )
          }}
        </p>
      </div>

      <div class="tournament-details__grid">
        <aside id="participation" class="tournament-details__aside">
          <h2>Участие в турнире</h2>

          <div class="details-field">
            <span>Даты проведения</span>
            <strong>
              {{
 formatTournamentDateRange(
                tournament.startDate,
                tournament.endDate,
              )
              }}
            </strong>
          </div>

          <div class="details-field">
            <span>Приём заявок до</span>
            <strong>
              {{
 tournament.registrationDeadline
                ? formatDateTime(tournament.registrationDeadline)
                : 'Срок не указан'
              }}
            </strong>
          </div>


          <CoachApplicationPanel v-if="isCoach" :key="tournament.id" :tournament="tournament" />

          <RouterLink v-else-if="canApply && !authStore.isAuthenticated"
                      :to="{
    name: 'login',
    query: { redirect: route.fullPath },
  }"
                      class="btn btn-primary tournament-details__button">
            Войти, чтобы подать заявку
          </RouterLink>

          <p v-else-if="canApply && authStore.isAuthenticated"
             class="tournament-details__notice">
            Подача заявок доступна пользователям
            с ролью «Тренер».
          </p>

          <p v-else
             class="tournament-details__notice">
            Подача заявок сейчас недоступна.
          </p>

        </aside>

        <div class="tournament-details__content">
          <nav id="tournament-sections"
               class="tournament-details__sections"
               aria-label="Разделы турнира">
            <button v-for="tab in tabs"
                    :key="tab.id"
                    type="button"
                    class="btn btn-outline"
                    :aria-controls="tab.id"
                    :aria-pressed="activeTab === tab.id"
                    @click="selectTab(tab.id)">
              {{ tab.label }}
            </button>
          </nav>

          <div class="tournament-details__panels">
            <section v-show="activeTab === 'overview'"
                     id="overview"
                     class="tournament-details__main">
              <h2>О турнире</h2>

              <p class="tournament-details__description">
                {{ tournament.description || 'Описание пока не добавлено.' }}
              </p>
            </section>

            <section v-show="activeTab === 'disciplines'"
                     id="disciplines"
                     class="tournament-disciplines tournament-details__main">
              <h2>Дисциплины</h2>
              <p v-if="!tournament.disciplines.length">Дисциплины ещё не добавлены.</p>

              <article v-for="discipline in tournament.disciplines"
                       :key="discipline.id">
                <h3>{{ discipline.name }}</h3>

                <p v-if="discipline.description">
                  {{ discipline.description }}
                </p>
              </article>
            </section>

            <TournamentSchedulePanel v-if="hasSchedule"
                                     v-show="activeTab === 'schedule'"
                                     :tournament-id="tournament.id"
                                     :tournament-status="tournament.status" />

            <TournamentResultsPanel v-if="hasResults"
                                    v-show="activeTab === 'results'"
                                    :tournament-id="tournament.id" />
          </div>
        </div>
      </div>

    </template>
  </section>
</template>


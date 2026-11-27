
<script setup lang="ts">import { computed, onUnmounted, ref, watch } from 'vue'
import { getTournamentSchedule } from '@/api/schedule'
import { getTournamentResults } from '@/api/results'
import '@/styles/components/tournament-schedule.css'
import type {
  TournamentStatus,
} from '@/types/tournament'

import type {
  TournamentSchedule,
} from '@/types/schedule'

import type {
  TournamentResults,
  ResultMatch,
} from '@/types/results'

const props = defineProps<{
  tournamentId: number
  tournamentStatus: TournamentStatus
}>()

const schedule = ref<TournamentSchedule | null>(null)
const results = ref<TournamentResults | null>(null)

const selectedDisciplineId = ref(0)

const loading = ref(false)
const error = ref('')
const resultsError = ref('')

let controller: AbortController | null = null

const selectedDiscipline = computed(() =>
  schedule.value?.disciplines.find(
    item => item.disciplineId === selectedDisciplineId.value,
  ) ?? null,
)

const resultsByMatch = computed(() => {
  const map = new Map<number, ResultMatch>()

  for (const discipline of results.value?.disciplines ?? []) {
    for (const match of discipline.matches) {
      map.set(match.matchId, match)
    }
  }

  return map
})

const statusLabels: Record<string, string> = {
  Scheduled: 'Запланирован',
  InProgress: 'Проводится',
  Completed: 'Завершён',
  Cancelled: 'Отменён',
}

function statusLabel(status: string): string {
  return statusLabels[status] ?? status
}

function matchTime(value: string | null): string {
  if (!value) return 'Время не назначено'

  return new Date(value).toLocaleString('ru-RU', {
    dateStyle: 'medium',
    timeStyle: 'short',
  })
}

function sideScore(
  matchId: number,
  sideNumber: number,
): string | null {
  const match = resultsByMatch.value.get(matchId)

  const score = match?.sides.find(
    side => side.number === sideNumber,
  )?.totalScore

  if (score === undefined) return null

  return new Intl.NumberFormat('ru-RU', {
    maximumFractionDigits: 2,
  }).format(score)
}

async function load() {
  controller?.abort()

  const current = new AbortController()
  controller = current

  loading.value = true
  error.value = ''
  resultsError.value = ''
  results.value = null

  try {
    const loaded = await getTournamentSchedule(
      props.tournamentId,
      current.signal,
    )

    if (current.signal.aborted) return

    schedule.value = loaded

    if (!loaded.disciplines.some(
      item => item.disciplineId === selectedDisciplineId.value,
    )) {
      selectedDisciplineId.value =
        loaded.disciplines[0]?.disciplineId ?? 0
    }

    if (
      props.tournamentStatus === 'InProgress' ||
      props.tournamentStatus === 'Completed'
    ) {
      try {
        const result = await getTournamentResults(
          props.tournamentId,
          current.signal,
        )

        if (!current.signal.aborted) {
          results.value = result
        }
      } catch {
        if (!current.signal.aborted) {
          resultsError.value =
            'Баллы временно недоступны. ' +
            'Расписание продолжает отображаться.'
        }
      }
    }
  } catch (err) {
    if (!current.signal.aborted) {
      schedule.value = null

      error.value = err instanceof Error
        ? err.message
        : 'Не удалось получить расписание.'
    }
  } finally {
    if (!current.signal.aborted) {
      loading.value = false
    }
  }
}

watch(
  () => [props.tournamentId, props.tournamentStatus],
  () => { void load() },
  { immediate: true },
)

onUnmounted(() => controller?.abort())</script>

<template>
  <section id="schedule" class="schedule-panel">
    <div class="schedule-panel__heading">
      <div>
        <h2>Расписание выступлений</h2>
        <p>
          Матчи, заезды и участвующие команды по дисциплинам.
        </p>
      </div>

      <button type="button"
              class="btn btn-outline"
              :disabled="loading"
              @click="load">
        Обновить расписание
      </button>
    </div>

    <p v-if="error"
       class="schedule-panel__error"
       role="alert">
      {{ error }}
    </p>

    <p v-if="loading" class="schedule-panel__empty">
      Загрузка расписания...
    </p>

    <template v-else-if="schedule && !error">
      <p v-if="resultsError" class="schedule-panel__note">
        {{ resultsError }}
      </p>

      <p v-if="!schedule.disciplines.length"
         class="schedule-panel__empty">
        Дисциплины ещё не добавлены.
      </p>

      <template v-else>
        <div class="schedule-panel__toolbar">
          <label>
            Дисциплина

            <select v-model.number="selectedDisciplineId">
              <option v-for="discipline in schedule.disciplines"
                      :key="discipline.disciplineId"
                      :value="discipline.disciplineId">
                {{ discipline.name }}
              </option>
            </select>
          </label>
        </div>

        <template v-if="selectedDiscipline">
          <p v-if="!selectedDiscipline.matches.length"
             class="schedule-panel__empty">
            Расписание этой дисциплины пока не сформировано.
          </p>

          <div v-else class="schedule-panel__list">
            <article v-for="match in selectedDiscipline.matches"
                     :key="match.matchId"
                     class="schedule-panel__match">
              <div class="schedule-panel__match-heading">
                <div>
                  <h3>
                    {{
                      match.name ||
                      (selectedDiscipline.format === 'Run'
                        ? `Заезд №${match.number}`
                        : `Матч №${match.number}`)
                    }}
                  </h3>

                  <p>
                    <span aria-hidden="true">◷</span>
                    {{ matchTime(match.scheduledAt) }}
                  </p>
                </div>

                <span class="schedule-panel__status"
                      :class="`schedule-panel__status--${match.status}`">
                  {{ statusLabel(match.status) }}
                </span>
              </div>

              <div class="schedule-panel__sides">
                <div v-for="side in match.sides"
                     :key="side.number"
                     class="schedule-panel__side">
                  <span class="schedule-panel__side-name">
                    {{
                      side.name ||
                      `Сторона №${side.number}`
                    }}
                  </span>

                  <strong>
                    {{
                      side.teams
                        .map(team => team.name)
                        .join(', ')
                    }}
                  </strong>

                  <p v-if="
                      match.status === 'Completed' &&
                      sideScore(match.matchId, side.number) !== null
                    "
                     class="schedule-panel__score">
                    Баллы:
                    <strong>
                      {{ sideScore(match.matchId, side.number) }}
                    </strong>
                  </p>
                </div>
              </div>
            </article>
          </div>
        </template>
      </template>
    </template>
  </section>
</template>

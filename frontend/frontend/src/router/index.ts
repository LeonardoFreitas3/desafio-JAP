import { createRouter, createWebHistory } from 'vue-router'
import DashboardView from '@/views/DashboardView.vue'
import VeiculosListView from '@/views/veiculos/VeiculosListView.vue'
import VeiculoFormView from '@/views/veiculos/VeiculoFormView.vue'
import ClientesListView from '@/views/clientes/ClientesListView.vue'
import ClienteFormView from '@/views/clientes/ClienteFormView.vue'
import ContratosListView from '@/views/contratos/ContratosListView.vue'
import ContratoFormView from '@/views/contratos/ContratoFormView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'dashboard', component: DashboardView },

    { path: '/veiculos', name: 'veiculos-list', component: VeiculosListView },
    { path: '/veiculos/novo', name: 'veiculo-create', component: VeiculoFormView },
    { path: '/veiculos/:id/editar', name: 'veiculo-edit', component: VeiculoFormView, props: true },

    { path: '/clientes', name: 'clientes-list', component: ClientesListView },
    { path: '/clientes/novo', name: 'cliente-create', component: ClienteFormView },
    { path: '/clientes/:id/editar', name: 'cliente-edit', component: ClienteFormView, props: true },

    { path: '/contratos', name: 'contratos-list', component: ContratosListView },
    { path: '/contratos/novo', name: 'contrato-create', component: ContratoFormView }
  ]
})

export default router
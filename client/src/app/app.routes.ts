import { Routes } from '@angular/router';
import { PersonagemListComponent } from './components/personagem-list/personagem-list.component';
import { CombateComponent } from './components/combate/combate.component';

export const routes: Routes = [
  { path: '', redirectTo: '/personagens', pathMatch: 'full' },
  { path: 'personagens', component: PersonagemListComponent },
  { path: 'combate', component: CombateComponent },
  { path: 'efeitos', component: PersonagemListComponent }, // Placeholder
  { path: '**', redirectTo: '/personagens' }
];
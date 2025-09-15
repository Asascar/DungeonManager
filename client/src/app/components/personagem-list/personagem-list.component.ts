import { Component, OnInit } from '@angular/core';
import { PersonagemService } from '../../services/personagem.service';
import { Personagem } from '../../models/personagem.model';

@Component({
  selector: 'app-personagem-list',
  templateUrl: './personagem-list.component.html',
  styleUrls: ['./personagem-list.component.scss']
})
export class PersonagemListComponent implements OnInit {
  personagens: Personagem[] = [];
  pjs: Personagem[] = [];
  pdms: Personagem[] = [];
  activeTab: 'all' | 'pjs' | 'pdms' = 'all';
  loading = false;

  constructor(private personagemService: PersonagemService) { }

  ngOnInit(): void {
    this.loadPersonagens();
  }

  loadPersonagens(): void {
    this.loading = true;
    this.personagemService.getAll().subscribe({
      next: (data) => {
        this.personagens = data;
        this.pjs = data.filter(p => p.isPJ);
        this.pdms = data.filter(p => !p.isPJ);
        this.loading = false;
      },
      error: (error) => {
        console.error('Erro ao carregar personagens:', error);
        this.loading = false;
      }
    });
  }

  getCurrentPersonagens(): Personagem[] {
    switch (this.activeTab) {
      case 'pjs': return this.pjs;
      case 'pdms': return this.pdms;
      default: return this.personagens;
    }
  }

  toggleStatus(personagem: Personagem): void {
    this.personagemService.toggleStatus(personagem.idPersonagem).subscribe({
      next: () => {
        personagem.status = !personagem.status;
      },
      error: (error) => {
        console.error('Erro ao alterar status:', error);
      }
    });
  }

  deletePersonagem(id: number): void {
    if (confirm('Tem certeza que deseja excluir este personagem?')) {
      this.personagemService.delete(id).subscribe({
        next: () => {
          this.loadPersonagens();
        },
        error: (error) => {
          console.error('Erro ao excluir personagem:', error);
        }
      });
    }
  }

  clonePersonagem(id: number): void {
    this.personagemService.clone(id).subscribe({
      next: () => {
        this.loadPersonagens();
      },
      error: (error) => {
        console.error('Erro ao clonar personagem:', error);
      }
    });
  }
}
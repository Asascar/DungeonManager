import { Component, OnInit } from '@angular/core';
import { PersonagemService } from '../../services/personagem.service';
import { Personagem } from '../../models/personagem.model';

@Component({
  selector: 'app-combate',
  templateUrl: './combate.component.html',
  styleUrls: ['./combate.component.scss']
})
export class CombateComponent implements OnInit {
  personagens: Personagem[] = [];
  personagensSelecionados: Personagem[] = [];
  combateAtivo = false;
  rodadaAtual = 1;
  turnoAtual = 0;
  loading = false;

  constructor(private personagemService: PersonagemService) { }

  ngOnInit(): void {
    this.loadPersonagens();
  }

  loadPersonagens(): void {
    this.loading = true;
    this.personagemService.getAtivos().subscribe({
      next: (data) => {
        this.personagens = data;
        this.loading = false;
      },
      error: (error) => {
        console.error('Erro ao carregar personagens:', error);
        this.loading = false;
      }
    });
  }

  togglePersonagemSelecionado(personagem: Personagem): void {
    const index = this.personagensSelecionados.findIndex(p => p.idPersonagem === personagem.idPersonagem);
    if (index > -1) {
      this.personagensSelecionados.splice(index, 1);
    } else {
      this.personagensSelecionados.push(personagem);
    }
  }

  isPersonagemSelecionado(personagem: Personagem): boolean {
    return this.personagensSelecionados.some(p => p.idPersonagem === personagem.idPersonagem);
  }

  definirIniciativa(personagem: Personagem, iniciativa: number): void {
    personagem.iniciativa = iniciativa;
  }

  iniciarCombate(): void {
    if (this.personagensSelecionados.length === 0) {
      alert('Selecione pelo menos um personagem para iniciar o combate!');
      return;
    }

    // Ordenar por iniciativa (maior para menor)
    this.personagensSelecionados.sort((a, b) => b.iniciativa - a.iniciativa);
    this.combateAtivo = true;
    this.rodadaAtual = 1;
    this.turnoAtual = 0;
  }

  finalizarCombate(): void {
    this.combateAtivo = false;
    this.personagensSelecionados = [];
    this.rodadaAtual = 1;
    this.turnoAtual = 0;
  }

  avancarTurno(): void {
    this.turnoAtual++;
    if (this.turnoAtual >= this.personagensSelecionados.length) {
      this.avancarRodada();
    }
  }

  avancarRodada(): void {
    this.rodadaAtual++;
    this.turnoAtual = 0;
  }

  getPersonagemAtual(): Personagem | null {
    if (this.personagensSelecionados.length === 0 || this.turnoAtual >= this.personagensSelecionados.length) {
      return null;
    }
    return this.personagensSelecionados[this.turnoAtual];
  }

  subirPersonagem(index: number): void {
    if (index > 0) {
      const personagem = this.personagensSelecionados[index];
      this.personagensSelecionados.splice(index, 1);
      this.personagensSelecionados.splice(index - 1, 0, personagem);
    }
  }

  descerPersonagem(index: number): void {
    if (index < this.personagensSelecionados.length - 1) {
      const personagem = this.personagensSelecionados[index];
      this.personagensSelecionados.splice(index, 1);
      this.personagensSelecionados.splice(index + 1, 0, personagem);
    }
  }

  atualizarHP(personagem: Personagem, novoHP: number): void {
    personagem.hpAtual = Math.max(0, Math.min(novoHP, personagem.hpMaximo));
  }

  atualizarCA(personagem: Personagem, novaCA: number): void {
    personagem.ca = novaCA;
  }
}
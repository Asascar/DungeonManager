import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Personagem, CreatePersonagem, UpdatePersonagem, CreateCondicao } from '../models/personagem.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PersonagemService {
  private apiUrl = `${environment.apiUrl}/personagens`;

  constructor(private http: HttpClient) { }

  getAll(): Observable<Personagem[]> {
    return this.http.get<Personagem[]>(this.apiUrl);
  }

  getPJs(): Observable<Personagem[]> {
    return this.http.get<Personagem[]>(`${this.apiUrl}/pjs`);
  }

  getPDMs(): Observable<Personagem[]> {
    return this.http.get<Personagem[]>(`${this.apiUrl}/pdms`);
  }

  getAtivos(): Observable<Personagem[]> {
    return this.http.get<Personagem[]>(`${this.apiUrl}/ativos`);
  }

  getById(id: number): Observable<Personagem> {
    return this.http.get<Personagem>(`${this.apiUrl}/${id}`);
  }

  create(personagem: CreatePersonagem): Observable<Personagem> {
    return this.http.post<Personagem>(this.apiUrl, personagem);
  }

  update(id: number, personagem: UpdatePersonagem): Observable<Personagem> {
    return this.http.put<Personagem>(`${this.apiUrl}/${id}`, personagem);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  toggleStatus(id: number): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/toggle-status`, {});
  }

  clone(id: number): Observable<Personagem> {
    return this.http.post<Personagem>(`${this.apiUrl}/${id}/clone`, {});
  }

  adicionarCondicao(id: number, condicao: CreateCondicao): Observable<Personagem> {
    return this.http.post<Personagem>(`${this.apiUrl}/${id}/condicoes`, condicao);
  }

  removerCondicao(id: number, condicaoId: number): Observable<Personagem> {
    return this.http.delete<Personagem>(`${this.apiUrl}/${id}/condicoes/${condicaoId}`);
  }

  atualizarHP(id: number, novoHp: number): Observable<Personagem> {
    return this.http.patch<Personagem>(`${this.apiUrl}/${id}/hp`, novoHp);
  }

  atualizarCA(id: number, novaCA: number): Observable<Personagem> {
    return this.http.patch<Personagem>(`${this.apiUrl}/${id}/ca`, novaCA);
  }
}
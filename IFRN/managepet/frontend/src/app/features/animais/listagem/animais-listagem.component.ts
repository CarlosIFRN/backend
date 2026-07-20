import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { environment } from '../../../../environments/environment';
import { AnimaisService } from '../../../core/animais/animais.service';
import { Animal } from '../../../core/models/animal.model';

@Component({
  selector: 'app-animais-listagem',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './animais-listagem.component.html',
  styleUrl: './animais-listagem.component.css',
})
export class AnimaisListagemComponent {
  private readonly animaisService = inject(AnimaisService);

  readonly apiOrigin = environment.apiUrl.replace(/\/api\/?$/, '');
  readonly animais = signal<Animal[]>([]);
  readonly carregando = signal(false);
  readonly erro = signal<string | null>(null);
  readonly busca = signal('');

  constructor() {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set(null);

    this.animaisService.listar(this.busca() || undefined).subscribe({
      next: (animais) => {
        this.animais.set(animais);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set('Não foi possível carregar os animais.');
        this.carregando.set(false);
      },
    });
  }

  excluir(animal: Animal): void {
    if (!confirm(`Excluir o animal "${animal.nome}"? Essa ação não pode ser desfeita.`)) {
      return;
    }

    this.animaisService.excluir(animal.id).subscribe({
      next: () => this.carregar(),
      error: () => this.erro.set('Não foi possível excluir o animal.'),
    });
  }

  fotoUrl(animal: Animal): string | null {
    return animal.foto ? `${this.apiOrigin}${animal.foto}` : null;
  }
}

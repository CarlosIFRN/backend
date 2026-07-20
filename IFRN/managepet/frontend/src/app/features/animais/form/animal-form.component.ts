import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { AnimaisService } from '../../../core/animais/animais.service';
import { ViaCepService } from '../../../core/cep/via-cep.service';
import { AnimalUpsert } from '../../../core/models/animal.model';

@Component({
  selector: 'app-animal-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './animal-form.component.html',
  styleUrl: './animal-form.component.css',
})
export class AnimalFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly animaisService = inject(AnimaisService);
  private readonly viaCepService = inject(ViaCepService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly apiOrigin = environment.apiUrl.replace(/\/api\/?$/, '');
  readonly animalId = signal<number | null>(null);
  readonly modoEdicao = signal(false);
  readonly salvando = signal(false);
  readonly erro = signal<string | null>(null);
  readonly consultandoCep = signal(false);
  readonly erroCep = signal<string | null>(null);
  readonly fotoPreview = signal<string | null>(null);
  private fotoBase64: string | null = null;
  private fotoAlterada = false;

  readonly form = this.fb.nonNullable.group({
    nome: ['', Validators.required],
    especie: ['', Validators.required],
    idade: this.fb.control<number | null>(null),
    peso: [0, [Validators.required, Validators.min(0.01)]],
    dataNascimento: ['', Validators.required],
    tutor: this.fb.nonNullable.group({
      nome: ['', Validators.required],
      telefone: [''],
      endereco: this.fb.nonNullable.group({
        cep: ['', [Validators.required, Validators.pattern(/^\d{8}$/)]],
        logradouro: ['', Validators.required],
        numero: ['', Validators.required],
        bairro: ['', Validators.required],
        cidade: ['', Validators.required],
        uf: ['', [Validators.required, Validators.pattern(/^[A-Za-z]{2}$/)]],
      }),
    }),
  });

  constructor() {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      const id = Number(idParam);
      this.animalId.set(id);
      this.modoEdicao.set(true);
      this.carregarAnimal(id);
    }
  }

  private carregarAnimal(id: number): void {
    this.animaisService.buscarPorId(id).subscribe({
      next: (animal) => {
        this.form.patchValue({
          nome: animal.nome,
          especie: animal.especie,
          idade: animal.idade,
          peso: animal.peso,
          dataNascimento: animal.dataNascimento,
          tutor: {
            nome: animal.tutor.nome,
            telefone: animal.tutor.telefone ?? '',
            endereco: animal.tutor.endereco,
          },
        });
        if (animal.foto) {
          this.fotoPreview.set(`${this.apiOrigin}${animal.foto}`);
        }
      },
      error: () => this.erro.set('Não foi possível carregar os dados do animal.'),
    });
  }

  onCepBlur(): void {
    const cepControl = this.form.controls.tutor.controls.endereco.controls.cep;
    const cep = cepControl.value.replace(/\D/g, '');

    if (cep.length !== 8) {
      return;
    }

    this.consultandoCep.set(true);
    this.erroCep.set(null);

    this.viaCepService.consultar(cep).subscribe({
      next: (resultado) => {
        this.consultandoCep.set(false);
        if (resultado.erro) {
          this.erroCep.set('CEP não encontrado. Preencha o endereço manualmente.');
          return;
        }

        this.form.controls.tutor.controls.endereco.patchValue({
          logradouro: resultado.logradouro,
          bairro: resultado.bairro,
          cidade: resultado.localidade,
          uf: resultado.uf,
        });
      },
      error: () => {
        this.consultandoCep.set(false);
        this.erroCep.set('Não foi possível consultar o CEP. Preencha o endereço manualmente.');
      },
    });
  }

  onFotoSelecionada(event: Event): void {
    const input = event.target as HTMLInputElement;
    const arquivo = input.files?.[0];

    if (!arquivo) {
      return;
    }

    const leitor = new FileReader();
    leitor.onload = () => {
      const resultado = leitor.result as string;
      this.fotoBase64 = resultado;
      this.fotoAlterada = true;
      this.fotoPreview.set(resultado);
    };
    leitor.readAsDataURL(arquivo);
  }

  salvar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.salvando.set(true);
    this.erro.set(null);

    const valor = this.form.getRawValue();
    const payload: AnimalUpsert = {
      nome: valor.nome,
      especie: valor.especie,
      idade: valor.idade,
      peso: valor.peso,
      dataNascimento: valor.dataNascimento,
      tutor: {
        nome: valor.tutor.nome,
        telefone: valor.tutor.telefone || null,
        endereco: {
          ...valor.tutor.endereco,
          cep: valor.tutor.endereco.cep.replace(/\D/g, ''),
          uf: valor.tutor.endereco.uf.toUpperCase(),
        },
      },
    };

    if (this.fotoAlterada && this.fotoBase64) {
      payload.foto = this.fotoBase64;
    }

    const id = this.animalId();
    const operacao = this.modoEdicao() && id
      ? this.animaisService.atualizar(id, payload)
      : this.animaisService.criar(payload);

    operacao.subscribe({
      next: () => {
        this.salvando.set(false);
        this.router.navigate(['/animais']);
      },
      error: (err: HttpErrorResponse) => {
        this.salvando.set(false);
        this.erro.set(err.error?.message ?? 'Não foi possível salvar o animal.');
      },
    });
  }

  cancelar(): void {
    this.router.navigate(['/animais']);
  }
}

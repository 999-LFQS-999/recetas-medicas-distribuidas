<?php

namespace Database\Seeders;

use App\Models\Receta;
use Illuminate\Database\Seeder;

class RecetaSeeder extends Seeder
{
    public function run(): void
    {
        Receta::create([
            'codigo_unico' => 'REC-001',
            'ci_paciente' => '1234567',
            'nombre_paciente' => 'Juan Perez',
            'fecha' => '2026-11-30',
            'diagnostico' => 'Infeccion respiratoria aguda',
            'medicamentos' => 'Amoxicilina 500mg c/8h, Paracetamol 500mg c/8h',
            'estado' => 'emitida',
        ]);

        Receta::create([
            'codigo_unico' => 'REC-002',
            'ci_paciente' => '1234567',
            'nombre_paciente' => 'Juan Perez',
            'fecha' => '2026-11-28',
            'diagnostico' => 'Gastritis aguda',
            'medicamentos' => 'Omeprazol 20mg c/24h',
            'estado' => 'vendida',
        ]);

        Receta::create([
            'codigo_unico' => 'REC-003',
            'ci_paciente' => '7654321',
            'nombre_paciente' => 'Maria Gomez',
            'fecha' => '2026-11-30',
            'diagnostico' => 'Migraña tensional',
            'medicamentos' => 'Ibuprofeno 400mg c/8h',
            'estado' => 'emitida',
        ]);

        Receta::factory()->count(5)->create();
    }
}

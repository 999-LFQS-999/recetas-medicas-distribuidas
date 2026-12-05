<?php

namespace Database\Factories;

use App\Models\Receta;
use Illuminate\Database\Eloquent\Factories\Factory;

class RecetaFactory extends Factory
{
    protected $model = Receta::class;

    public function definition(): array
    {
        return [
            'codigo_unico' => 'REC-' . $this->faker->unique()->numerify('###'),
            'ci_paciente' => $this->faker->numerify('#######'),
            'nombre_paciente' => $this->faker->name(),
            'fecha' => $this->faker->date('Y-m-d'),
            'diagnostico' => $this->faker->randomElement([
                'Infeccion respiratoria aguda',
                'Gastritis cronica',
                'Hipertension arterial',
                'Migraña tensional',
                'Faringoamigdalitis bacteriana'
            ]),
            'medicamentos' => $this->faker->randomElement([
                'Amoxicilina 500mg cada 8h por 7 dias, Paracetamol 500mg cada 8h',
                'Omeprazol 20mg en ayunas por 14 dias',
                'Losartan 50mg cada 24h por 30 dias',
                'Ibuprofeno 400mg cada 8h por 5 dias',
                'Azitromicina 500mg cada 24h por 3 dias'
            ]),
            'estado' => 'emitida',
        ];
    }
}

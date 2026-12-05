<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Receta extends Model
{
    use HasFactory;

    protected $table = 'recetas';

    protected $fillable = [
        'codigo_unico',
        'ci_paciente',
        'nombre_paciente',
        'fecha',
        'diagnostico',
        'medicamentos',
        'estado',
    ];
}

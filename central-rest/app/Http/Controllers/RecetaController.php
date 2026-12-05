<?php

namespace App\Http\Controllers;

use App\Models\Receta;
use Illuminate\Http\Request;

class RecetaController extends Controller
{
    public function index(Request $request)
    {
        if ($request->filled('ci')) {
            return response()->json(
                Receta::where('ci_paciente', $request->query('ci'))
                    ->orWhere('codigo_unico', $request->query('ci'))
                    ->orderBy('id', 'desc')
                    ->get()
            );
        }
        return response()->json(Receta::orderBy('id', 'desc')->get());
    }

    public function store(Request $request)
    {
        $receta = Receta::create([
            'codigo_unico'    => $request->input('codigo_unico'),
            'ci_paciente'     => $request->input('ci_paciente'),
            'nombre_paciente' => $request->input('nombre_paciente'),
            'fecha'           => $request->input('fecha', date('Y-m-d')),
            'diagnostico'     => $request->input('diagnostico'),
            'medicamentos'    => $request->input('medicamentos'),
            'estado'          => $request->input('estado', 'emitida'),
        ]);

        return response()->json([
            'mensaje' => 'Receta medica registrada con exito en el Sistema Central',
            'data'    => $receta
        ], 201);
    }

    public function show($ci)
    {
        $recetas = Receta::where('ci_paciente', $ci)
            ->orWhere('codigo_unico', $ci)
            ->orderBy('id', 'desc')
            ->get();

        return response()->json($recetas);
    }
}

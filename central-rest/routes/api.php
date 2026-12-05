<?php

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Route;
use App\Http\Controllers\RecetaController;

Route::get('/user', function (Request $request) {
    return $request->user();
})->middleware('auth:sanctum');

Route::get('/receta', [RecetaController::class, 'index']);
Route::post('/receta', [RecetaController::class, 'store']);
Route::get('/receta/{ci}', [RecetaController::class, 'show']);

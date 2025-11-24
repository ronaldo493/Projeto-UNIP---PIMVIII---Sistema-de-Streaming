package com.pim8.musicplay

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

@Parcelize
data class Conteudo(
    val id: Int,
    val titulo: String,
    val tipo: String,
    val criadorID: Int,
    val nomeCriador: String,
    val arquivo: String,
    val qtdVisualizacoes: Int,
    val imagem: String?
) : Parcelable

package com.pim8.musicplay

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

@Parcelize
data class PlaylistDetails(
    val id: Int,
    val nome: String,
    val nomeCriador: String,
    val musicas: List<Conteudo>
) : Parcelable

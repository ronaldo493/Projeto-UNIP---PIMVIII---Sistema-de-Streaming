package com.pim8.musicplay

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

@Parcelize
data class Playlist(
    val id: Int,
    val nome: String,
    val usuarioID: Int,
    val fotoPLaylist: String
) : Parcelable

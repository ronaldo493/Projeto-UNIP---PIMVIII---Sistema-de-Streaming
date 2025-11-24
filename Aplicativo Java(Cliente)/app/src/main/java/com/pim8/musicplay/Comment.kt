package com.pim8.musicplay

import android.os.Parcelable
import com.google.gson.annotations.SerializedName
import kotlinx.parcelize.Parcelize

@Parcelize
data class Comment(
    val id: Int,
    @SerializedName("playlistID") val playlistId: Int,
    @SerializedName("usuarioID") val userId: Int,
    val texto: String,
    val dataCriacao: String,
    val nomeUsuario: String
) : Parcelable

package com.pim8.musicplay

import android.os.Parcelable
import kotlinx.parcelize.Parcelize

@Parcelize
data class Track(
    val trackNumber: Int,
    val name: String,
    val duration: String
) : Parcelable

package com.pim8.musicplay

import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.ImageView
import android.widget.TextView
import androidx.recyclerview.widget.RecyclerView

class TrackAdapter(
    private val tracks: List<Track>,
    private val onTrackClicked: (Track) -> Unit // Listener para o clique na faixa
) : RecyclerView.Adapter<TrackAdapter.TrackViewHolder>() {

    // ViewHolder contém as referências para as views de cada item da lista
    class TrackViewHolder(itemView: View) : RecyclerView.ViewHolder(itemView) {
        val trackNumber: TextView = itemView.findViewById(R.id.track_number_text_view)
        val trackName: TextView = itemView.findViewById(R.id.track_name_text_view)
        val trackDuration: TextView = itemView.findViewById(R.id.track_duration_text_view)
        val playIcon: ImageView = itemView.findViewById(R.id.play_icon_image_view)
    }

    // Cria novas views (invocado pelo layout manager)
    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): TrackViewHolder {
        val view = LayoutInflater.from(parent.context)
            .inflate(R.layout.item_track, parent, false)
        return TrackViewHolder(view)
    }

    // Substitui o conteúdo de uma view (invocado pelo layout manager)
    override fun onBindViewHolder(holder: TrackViewHolder, position: Int) {
        val track = tracks[position]
        holder.trackNumber.text = track.trackNumber.toString()
        holder.trackName.text = track.name
        holder.trackDuration.text = track.duration

        // Define o listener de clique no item inteiro da lista
        holder.itemView.setOnClickListener {
            onTrackClicked(track)
        }
    }

    // Retorna o tamanho do seu dataset (invocado pelo layout manager)
    override fun getItemCount() = tracks.size
}

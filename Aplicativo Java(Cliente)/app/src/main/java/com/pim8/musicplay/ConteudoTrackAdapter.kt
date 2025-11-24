package com.pim8.musicplay

import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.ImageView
import android.widget.TextView
import androidx.recyclerview.widget.RecyclerView

class ConteudoTrackAdapter(
    private val conteudos: List<Conteudo>,
    private val onTrackClicked: (Conteudo) -> Unit // Listener para o clique na faixa
) : RecyclerView.Adapter<ConteudoTrackAdapter.ConteudoTrackViewHolder>() {

    // ViewHolder contém as referências para as views de cada item da lista
    class ConteudoTrackViewHolder(itemView: View) : RecyclerView.ViewHolder(itemView) {
        val trackNumber: TextView = itemView.findViewById(R.id.track_number_text_view)
        val trackName: TextView = itemView.findViewById(R.id.track_name_text_view)
        val trackDuration: TextView = itemView.findViewById(R.id.track_duration_text_view)
        val playIcon: ImageView = itemView.findViewById(R.id.play_icon_image_view)
    }

    // Cria novas views (invocado pelo layout manager)
    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ConteudoTrackViewHolder {
        val view = LayoutInflater.from(parent.context)
            .inflate(R.layout.item_track, parent, false)
        return ConteudoTrackViewHolder(view)
    }

    // Substitui o conteúdo de uma view (invocado pelo layout manager)
    override fun onBindViewHolder(holder: ConteudoTrackViewHolder, position: Int) {
        val conteudo = conteudos[position]
        holder.trackNumber.text = (position + 1).toString()
        holder.trackName.text = conteudo.titulo
        holder.trackDuration.text = ""

        // Define o listener de clique no item inteiro da lista
        holder.itemView.setOnClickListener {
            onTrackClicked(conteudo)
        }
    }

    // Retorna o tamanho do seu dataset (invocado pelo layout manager)
    override fun getItemCount() = conteudos.size
}

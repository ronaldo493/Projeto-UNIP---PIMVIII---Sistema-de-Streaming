package com.pim8.musicplay

import android.util.Base64
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.Filter
import android.widget.Filterable
import android.widget.ImageView
import android.widget.TextView
import androidx.recyclerview.widget.RecyclerView
import com.bumptech.glide.Glide

class ConteudoAdapter(
    private var conteudos: MutableList<Conteudo>,
    private val onItemClicked: (Conteudo) -> Unit
) : RecyclerView.Adapter<ConteudoAdapter.ViewHolder>(), Filterable {

    private var conteudosFull: List<Conteudo> = conteudos.toList()

    class ViewHolder(view: View) : RecyclerView.ViewHolder(view) {
        val title: TextView = view.findViewById(R.id.song_title)
        val artist: TextView = view.findViewById(R.id.song_artist)
        val image: ImageView = view.findViewById(R.id.song_image)
    }

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ViewHolder {
        val view = LayoutInflater.from(parent.context).inflate(R.layout.item_song_horizontal, parent, false)
        return ViewHolder(view)
    }

    override fun onBindViewHolder(holder: ViewHolder, position: Int) {
        val conteudo = conteudos[position]
        holder.title.text = conteudo.titulo
        holder.artist.text = conteudo.nomeCriador

        if (!conteudo.imagem.isNullOrBlank()) {
            val base64Image = conteudo.imagem
            val pureBase64 = if (base64Image.contains(",")) {
                base64Image.substring(base64Image.indexOf(",") + 1)
            } else {
                base64Image
            }

            try {
                val imageBytes = Base64.decode(pureBase64, Base64.DEFAULT)
                Glide.with(holder.itemView.context)
                    .load(imageBytes)
                    .placeholder(R.drawable.transparent_placeholder)
                    .error(R.mipmap.ic_launcher)
                    .into(holder.image)
            } catch (e: IllegalArgumentException) {
                holder.image.setImageResource(R.mipmap.ic_launcher)
            }
        } else {
            holder.image.setImageResource(R.mipmap.ic_launcher)
        }

        holder.itemView.setOnClickListener {
            onItemClicked(conteudo)
        }
    }

    override fun getItemCount() = conteudos.size

    override fun getFilter(): Filter {
        return object : Filter() {
            override fun performFiltering(constraint: CharSequence?): FilterResults {
                val filteredList = mutableListOf<Conteudo>()
                if (constraint.isNullOrEmpty()) {
                    filteredList.addAll(conteudosFull)
                } else {
                    val filterPattern = constraint.toString().lowercase().trim()
                    for (item in conteudosFull) {
                        if (item.titulo.lowercase().contains(filterPattern) || item.nomeCriador.lowercase().contains(filterPattern)) {
                            filteredList.add(item)
                        }
                    }
                }
                val results = FilterResults()
                results.values = filteredList
                return results
            }

            @Suppress("UNCHECKED_CAST")
            override fun publishResults(constraint: CharSequence?, results: FilterResults?) {
                conteudos.clear()
                if (results?.values != null) {
                    conteudos.addAll(results.values as List<Conteudo>)
                }
                notifyDataSetChanged()
            }
        }
    }
}

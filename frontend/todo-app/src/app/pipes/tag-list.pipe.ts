import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'tagList',
  standalone: true
})
export class TagListPipe implements PipeTransform {
  transform(tags: Set<string> | string[]): string {
    const tagArray = tags instanceof Set ? Array.from(tags) : tags;
    return tagArray.join(', ');
  }
}